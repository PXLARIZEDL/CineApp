using System.Text.Json;
using CineApp.Models;

namespace CineApp.Services;

public class ReservaService
{
    private readonly string _rutaArchivo;
    private List<Reserva>   _reservas;
    private int             _contador;

    private static readonly JsonSerializerOptions _opts = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public ReservaService()
    {
        string baseDir      = AppContext.BaseDirectory;
        string raizProyecto = Path.GetFullPath(Path.Combine(baseDir, "..", "..", ".."));
        _rutaArchivo        = Path.Combine(raizProyecto, "Data", "reservas.json");

        if (!File.Exists(_rutaArchivo))
            File.WriteAllText(_rutaArchivo, "[]");

        _reservas = CargarDesdeJSON();
        _contador = _reservas.Count > 0 ? _reservas.Max(r => r.Id) + 1 : 1;
    }

    public Reserva CrearReserva(Pelicula pelicula, string nombreCliente,
        string horario, string tipoAsiento, int cantidad)
    {
        if (string.IsNullOrWhiteSpace(nombreCliente) || nombreCliente.Trim().Length < 3)
            throw new ArgumentException("El nombre debe tener al menos 3 caracteres.");
        if (string.IsNullOrWhiteSpace(horario))
            throw new ArgumentException("Debe seleccionar un horario.");
        if (cantidad < 1 || cantidad > 10)
            throw new ArgumentException("La cantidad debe estar entre 1 y 10 boletos.");

        var reserva = new Reserva
        {
            Id              = _contador++,
            Pelicula        = pelicula,
            NombreCliente   = nombreCliente.Trim(),
            HorarioElegido  = horario,
            TipoAsiento     = tipoAsiento,
            CantidadBoletos = cantidad,
            FechaReserva    = DateTime.Now
        };

        _reservas.Add(reserva);
        GuardarEnJSON();
        return reserva;
    }

    public List<Reserva> ObtenerTodas() => new(_reservas);

    public decimal CalcularTotal(Pelicula p, string tipo, int cantidad) =>
        (tipo == "VIP" ? p.PrecioVIP : p.Precio) * cantidad;

    public string GenerarConfirmacion(Reserva r) =>
        $"Reserva confirmada\n\n" +
        $"Pelicula:  {r.Pelicula.Titulo}\n" +
        $"Cliente:   {r.NombreCliente}\n" +
        $"Horario:   {r.HorarioElegido}\n" +
        $"Asiento:   {r.TipoAsiento}\n" +
        $"Boletos:   {r.CantidadBoletos}\n" +
        $"Total:     RD${r.TotalAPagar:N2}\n" +
        $"Codigo:    #{r.Id:D4}";

    private List<Reserva> CargarDesdeJSON()
    {
        try
        {
            string json = File.ReadAllText(_rutaArchivo);
            return JsonSerializer.Deserialize<List<Reserva>>(json, _opts) ?? new();
        }
        catch { return new(); }
    }

    private void GuardarEnJSON()
    {
        File.WriteAllText(_rutaArchivo, JsonSerializer.Serialize(_reservas, _opts));
    }
}
