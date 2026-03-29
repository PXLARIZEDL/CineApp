// ============================================================
// CAPA: Views  —  FormAgregarPelicula.cs
// Formulario para agregar una nueva película al JSON
// ============================================================

using CineApp.Models;

namespace CineApp;

public class FormAgregarPelicula : Form
{
    // Película creada (null si el usuario canceló)
    public Pelicula? PeliculaNueva { get; private set; }

    private TextBox       txtTitulo       = null!;
    private TextBox       txtGenero       = null!;
    private TextBox       txtDirector     = null!;
    private TextBox       txtSinopsis     = null!;
    private TextBox       txtHorarios     = null!;
    private TextBox       txtPrecio       = null!;
    private TextBox       txtPrecioVIP    = null!;
    private NumericUpDown nudDuracion     = null!;
    private ComboBox      cmbClasificacion = null!;
    private Button        btnGuardar      = null!;
    private Button        btnCancelar     = null!;

    public FormAgregarPelicula()
    {
        BuildUI();
    }

    private void BuildUI()
    {
        Text            = "➕ Agregar Nueva Película";
        Size            = new Size(500, 600);
        MinimumSize     = new Size(420, 540);
        StartPosition   = FormStartPosition.CenterParent;
        BackColor       = Color.FromArgb(22, 22, 38);
        ForeColor       = Color.White;
        Font            = new Font("Segoe UI", 9f);
        FormBorderStyle = FormBorderStyle.Sizable;

        // TableLayoutPanel hace el layout responsive automáticamente
        var table = new TableLayoutPanel
        {
            Dock        = DockStyle.Fill,
            ColumnCount = 2,
            Padding     = new Padding(20, 16, 20, 16),
            AutoScroll  = true,
            BackColor   = Color.Transparent
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38f));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62f));

        int row = 0;

        // Encabezado
        var lblHeader = new Label
        {
            Text      = "🎬 Nueva Película",
            Font      = new Font("Segoe UI", 12f, FontStyle.Bold),
            ForeColor = Color.FromArgb(255, 180, 50),
            Dock      = DockStyle.Fill,
            Height    = 40,
            BackColor = Color.Transparent
        };
        table.Controls.Add(lblHeader, 0, row);
        table.SetColumnSpan(lblHeader, 2);
        row++;

        // Campos
        txtTitulo        = AgregarCampo(table, "Título: *",          row++);
        txtGenero        = AgregarCampo(table, "Género: *",           row++);
        nudDuracion      = AgregarCampoNud(table, "Duración (min):",  row++);
        cmbClasificacion = AgregarCampoCombo(table, "Clasificación:", row++,
                               new[] { "G", "PG", "PG-13", "R", "NC-17" });
        txtDirector      = AgregarCampo(table, "Director:",           row++);
        txtSinopsis      = AgregarCampoMultilinea(table, "Sinopsis:", row++);
        txtHorarios      = AgregarCampo(table, "Horarios: *",         row++,
                               "Ej: 14:00, 18:00, 21:30");
        txtPrecio        = AgregarCampo(table, "Precio General: *",   row++, "350.00");
        txtPrecioVIP     = AgregarCampo(table, "Precio VIP: *",       row++, "550.00");

        // Nota campos obligatorios
        var lblNota = new Label
        {
            Text      = "* Campos obligatorios",
            ForeColor = Color.FromArgb(150, 150, 170),
            Dock      = DockStyle.Fill,
            BackColor = Color.Transparent,
            Margin    = new Padding(0, 4, 0, 0)
        };
        table.Controls.Add(lblNota, 0, row);
        table.SetColumnSpan(lblNota, 2);
        row++;

        // Botones
        var panelBotones = new FlowLayoutPanel
        {
            Dock          = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            BackColor     = Color.Transparent,
            Padding       = new Padding(0, 8, 0, 0),
            Height        = 52
        };

        btnCancelar = new Button
        {
            Text      = "Cancelar",
            Size      = new Size(100, 36),
            BackColor = Color.FromArgb(80, 80, 120),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor    = Cursors.Hand
        };
        btnCancelar.FlatAppearance.BorderSize = 0;
        btnCancelar.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

        btnGuardar = new Button
        {
            Text      = "✅ Guardar",
            Size      = new Size(110, 36),
            BackColor = Color.FromArgb(40, 160, 80),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
            Cursor    = Cursors.Hand
        };
        btnGuardar.FlatAppearance.BorderSize = 0;
        btnGuardar.Click += OnGuardarClick;

        panelBotones.Controls.Add(btnCancelar);
        panelBotones.Controls.Add(btnGuardar);
        table.Controls.Add(panelBotones, 0, row);
        table.SetColumnSpan(panelBotones, 2);

        Controls.Add(table);
    }

    // ── Guardar ───────────────────────────────────────────────
    private void OnGuardarClick(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTitulo.Text))
        { Aviso("El título es obligatorio."); return; }

        if (string.IsNullOrWhiteSpace(txtGenero.Text))
        { Aviso("El género es obligatorio."); return; }

        if (!TryParseDecimal(txtPrecio.Text, out decimal precio) || precio <= 0)
        { Aviso("Ingrese un precio general válido (ej: 350.00)."); return; }

        if (!TryParseDecimal(txtPrecioVIP.Text, out decimal precioVIP) || precioVIP <= 0)
        { Aviso("Ingrese un precio VIP válido (ej: 550.00)."); return; }

        var horarios = txtHorarios.Text
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(h => h.Trim())
            .Where(h => !string.IsNullOrEmpty(h))
            .ToList();

        if (horarios.Count == 0)
        { Aviso("Ingrese al menos un horario separado por coma\n(Ej: 14:00, 18:00, 21:30)."); return; }

        PeliculaNueva = new Pelicula
        {
            Titulo        = txtTitulo.Text.Trim(),
            Genero        = txtGenero.Text.Trim(),
            Duracion      = (int)nudDuracion.Value,
            Clasificacion = cmbClasificacion.SelectedItem?.ToString() ?? "PG-13",
            Director      = txtDirector.Text.Trim(),
            Sinopsis      = txtSinopsis.Text.Trim(),
            Horarios      = horarios,
            Precio        = precio,
            PrecioVIP     = precioVIP
        };

        DialogResult = DialogResult.OK;
        Close();
    }

    // ── Helpers ───────────────────────────────────────────────
    private static void Aviso(string msg) =>
        MessageBox.Show(msg, "Campo inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private static bool TryParseDecimal(string texto, out decimal valor) =>
        decimal.TryParse(texto.Replace(",", "."),
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture,
            out valor);

    private TextBox AgregarCampo(TableLayoutPanel t, string label, int row,
                                  string placeholder = "")
    {
        t.Controls.Add(MakeLabel(label), 0, row);
        var txt = new TextBox
        {
            Dock        = DockStyle.Fill,
            BackColor   = Color.FromArgb(45, 45, 70),
            ForeColor   = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Margin      = new Padding(0, 4, 0, 6)
        };
        if (!string.IsNullOrEmpty(placeholder))
            txt.PlaceholderText = placeholder;
        t.Controls.Add(txt, 1, row);
        return txt;
    }

    private TextBox AgregarCampoMultilinea(TableLayoutPanel t, string label, int row)
    {
        t.Controls.Add(MakeLabel(label), 0, row);
        var txt = new TextBox
        {
            Dock        = DockStyle.Fill,
            BackColor   = Color.FromArgb(45, 45, 70),
            ForeColor   = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Multiline   = true,
            Height      = 64,
            Margin      = new Padding(0, 4, 0, 6)
        };
        t.Controls.Add(txt, 1, row);
        t.RowStyles.Add(new RowStyle(SizeType.Absolute, 76f));
        return txt;
    }

    private NumericUpDown AgregarCampoNud(TableLayoutPanel t, string label, int row)
    {
        t.Controls.Add(MakeLabel(label), 0, row);
        var nud = new NumericUpDown
        {
            Dock      = DockStyle.Fill,
            BackColor = Color.FromArgb(45, 45, 70),
            ForeColor = Color.White,
            Minimum   = 1,
            Maximum   = 360,
            Value     = 120,
            Margin    = new Padding(0, 4, 0, 6)
        };
        t.Controls.Add(nud, 1, row);
        return nud;
    }

    private ComboBox AgregarCampoCombo(TableLayoutPanel t, string label, int row,
                                        string[] opciones)
    {
        t.Controls.Add(MakeLabel(label), 0, row);
        var cmb = new ComboBox
        {
            Dock          = DockStyle.Fill,
            BackColor     = Color.FromArgb(45, 45, 70),
            ForeColor     = Color.White,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin        = new Padding(0, 4, 0, 6)
        };
        cmb.Items.AddRange(opciones);
        cmb.SelectedIndex = 2;
        t.Controls.Add(cmb, 1, row);
        return cmb;
    }

    private static Label MakeLabel(string texto) => new()
    {
        Text      = texto,
        AutoSize  = false,
        Dock      = DockStyle.Fill,
        ForeColor = Color.FromArgb(200, 200, 220),
        BackColor = Color.Transparent,
        TextAlign = ContentAlignment.MiddleLeft,
        Margin    = new Padding(0, 4, 8, 6)
    };
}