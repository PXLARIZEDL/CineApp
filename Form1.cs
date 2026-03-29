using CineApp.Controllers;
using CineApp.Models;
using CineApp.Services;

namespace CineApp;

public partial class Form1 : Form
{
    private readonly PeliculaController _peliculaController;
    private readonly ReservaController  _reservaController;
    private readonly ReservaService     _reservaService;
    private readonly FacturaService     _facturaService;
    private Pelicula? _peliculaSeleccionada;

    public Form1()
    {
        InitializeComponent();
        var peliculaService = new PeliculaService();
        _reservaService     = new ReservaService();
        _facturaService     = new FacturaService();
        _peliculaController = new PeliculaController(peliculaService);
        _reservaController  = new ReservaController(_reservaService);
        ConectarEventos();
        CargarDatosIniciales();
    }

    private void ConectarEventos()
    {
        txtBusqueda.TextChanged           += OnBusquedaChanged;
        cmbGenero.SelectedIndexChanged    += OnGeneroChanged;
        lstPeliculas.SelectedIndexChanged += OnPeliculaSeleccionada;
        rbGeneral.CheckedChanged          += OnAsientoChanged;
        rbVIP.CheckedChanged              += OnAsientoChanged;
        nudCantidad.ValueChanged          += OnCantidadChanged;
        btnReservar.Click                 += OnReservarClick;
        btnLimpiar.Click                  += OnLimpiarClick;
        btnAgregarPelicula.Click          += OnAgregarPeliculaClick;
        btnVerFactura.Click               += OnVerFacturaClick;
    }

    private void CargarDatosIniciales()
    {
        try
        {
            var generos = _peliculaController.ObtenerGenerosDisponibles();
            cmbGenero.Items.Clear();
            cmbGenero.Items.AddRange(generos.ToArray());
            cmbGenero.SelectedIndex = 0;
            RefrescarLista(_peliculaController.ObtenerTodasLasPeliculas());
            CargarHistorial();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar los datos:\n\n{ex.Message}",
                "Error de inicio", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CargarHistorial()
    {
        lstReservas.Items.Clear();
        var reservas = _reservaService.ObtenerTodas();
        reservas.Reverse();
        foreach (var r in reservas)
            lstReservas.Items.Add(r.ResumenReserva);
    }

    private void OnBusquedaChanged(object? sender, EventArgs e) =>
        RefrescarLista(_peliculaController.BuscarPeliculas(txtBusqueda.Text));

    private void OnGeneroChanged(object? sender, EventArgs e) =>
        RefrescarLista(_peliculaController.FiltrarPorGenero(
            cmbGenero.SelectedItem?.ToString() ?? "Todos"));

    private void OnPeliculaSeleccionada(object? sender, EventArgs e)
    {
        if (lstPeliculas.SelectedItem is Pelicula p)
        {
            _peliculaSeleccionada = p;
            MostrarDetalle(p);
            CargarHorarios(p);
            ActualizarTotal();
        }
    }

    private void OnAsientoChanged(object? sender, EventArgs e)  => ActualizarTotal();
    private void OnCantidadChanged(object? sender, EventArgs e) => ActualizarTotal();

    private void OnReservarClick(object? sender, EventArgs e)
    {
        if (_peliculaSeleccionada is null)
        {
            MessageBox.Show("Seleccione una pelicula.", "Aviso",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var resultado = _reservaController.ProcesarReserva(
            pelicula:        _peliculaSeleccionada,
            nombreCliente:   txtNombreCliente.Text,
            horario:         cmbHorario.SelectedItem?.ToString() ?? "",
            tipoAsiento:     rbVIP.Checked ? "VIP" : "General",
            cantidadBoletos: (int)nudCantidad.Value
        );

        if (resultado.Exitoso)
        {
            lstReservas.Items.Insert(0, resultado.Reserva!.ResumenReserva);
            LimpiarFormulario();

            var resp = MessageBox.Show(
                "Reserva confirmada.\n\nDesea ver la factura ahora?",
                "Exito", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resp == DialogResult.Yes && resultado.Factura != null)
            {
                using var f = new FormFactura(resultado.Factura);
                f.ShowDialog(this);
            }
        }
        else
        {
            MessageBox.Show(resultado.Mensaje, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void OnVerFacturaClick(object? sender, EventArgs e)
    {
        int idx = lstReservas.SelectedIndex;
        if (idx < 0)
        {
            MessageBox.Show("Seleccione una reserva del historial primero.",
                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        // El historial está en orden inverso, calcular índice real
        var todasReservas = _reservaService.ObtenerTodas();
        int idxReal       = todasReservas.Count - 1 - idx;

        if (idxReal < 0 || idxReal >= todasReservas.Count) return;

        var reserva  = todasReservas[idxReal];
        var factura  = _facturaService.GenerarFactura(reserva);

        using var formFactura = new FormFactura(factura);
        formFactura.ShowDialog(this);
    }

    private void OnLimpiarClick(object? sender, EventArgs e) => LimpiarFormulario();

    private void OnAgregarPeliculaClick(object? sender, EventArgs e)
    {
        using var form = new FormAgregarPelicula();
        if (form.ShowDialog(this) == DialogResult.OK && form.PeliculaNueva != null)
        {
            try
            {
                _peliculaController.AgregarPelicula(form.PeliculaNueva);
                CargarDatosIniciales();
                var nueva = _peliculaController.ObtenerTodasLasPeliculas()
                    .FirstOrDefault(p => p.Titulo == form.PeliculaNueva.Titulo);
                if (nueva != null) lstPeliculas.SelectedItem = nueva;
                MessageBox.Show($"{form.PeliculaNueva.Titulo} agregada.",
                    "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void RefrescarLista(List<Pelicula> peliculas)
    {
        lstPeliculas.Items.Clear();
        foreach (var p in peliculas) lstPeliculas.Items.Add(p);
    }

    private void MostrarDetalle(Pelicula p)
    {
        lblTitulo.Text        = p.Titulo;
        lblGeneroDetalle.Text = $"Genero: {p.Genero}";
        lblDuracion.Text      = $"Duracion: {p.DuracionFormateada}";
        lblClasificacion.Text = $"Clasificacion: {p.Clasificacion}";
        lblDirector.Text      = $"Director: {p.Director}";
        lblSinopsis.Text      = p.Sinopsis;
        lblHorarios.Text      = p.HorariosTexto;
        lblPrecioGeneral.Text = $"General: RD${p.Precio:N2}";
        lblPrecioVIP.Text     = $"VIP: RD${p.PrecioVIP:N2}";
    }

    private void CargarHorarios(Pelicula p)
    {
        cmbHorario.Items.Clear();
        foreach (var h in p.Horarios) cmbHorario.Items.Add(h);
        cmbHorario.SelectedIndex = 0;
        cmbHorario.Enabled       = true;
    }

    private void ActualizarTotal()
    {
        if (_peliculaSeleccionada is null) return;
        string  tipo  = rbVIP.Checked ? "VIP" : "General";
        decimal total = _reservaController.CalcularPreviewTotal(
                            _peliculaSeleccionada, tipo, (int)nudCantidad.Value);
        lblTotalPreview.Text = $"Total estimado: RD${total:N2}";
    }

    private void LimpiarFormulario()
    {
        txtNombreCliente.Clear();
        rbGeneral.Checked = true;
        nudCantidad.Value = 1;
        if (cmbHorario.Items.Count > 0) cmbHorario.SelectedIndex = 0;
        lblTotalPreview.Text = "Total estimado: -";
    }
}
