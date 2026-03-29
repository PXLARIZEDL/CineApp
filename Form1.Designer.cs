namespace CineApp;

partial class Form1
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        tableMain          = new TableLayoutPanel();
        panelCatalogo      = new Panel();
        panelDetalle       = new Panel();
        panelReserva       = new Panel();
        panelHistorial     = new Panel();
        lblCatalogo        = new Label();
        lblBusqueda        = new Label();
        txtBusqueda        = new TextBox();
        lblFiltroGenero    = new Label();
        cmbGenero          = new ComboBox();
        lstPeliculas       = new ListBox();
        btnAgregarPelicula = new Button();
        lblDetalleTitulo   = new Label();
        lblTitulo          = new Label();
        lblGeneroDetalle   = new Label();
        lblDuracion        = new Label();
        lblClasificacion   = new Label();
        lblDirector        = new Label();
        lblSinopsisLabel   = new Label();
        lblSinopsis        = new Label();
        lblHorariosLabel   = new Label();
        lblHorarios        = new Label();
        lblPreciosLabel    = new Label();
        lblPrecioGeneral   = new Label();
        lblPrecioVIP       = new Label();
        lblReservaTitulo   = new Label();
        lblNombreLabel     = new Label();
        txtNombreCliente   = new TextBox();
        lblHorarioLabel    = new Label();
        cmbHorario         = new ComboBox();
        lblAsientoLabel    = new Label();
        rbGeneral          = new RadioButton();
        rbVIP              = new RadioButton();
        lblCantidadLabel   = new Label();
        nudCantidad        = new NumericUpDown();
        lblTotalPreview    = new Label();
        btnReservar        = new Button();
        btnLimpiar         = new Button();
        lblHistorialTitulo = new Label();
        lstReservas        = new ListBox();

        tableMain.SuspendLayout();
        panelCatalogo.SuspendLayout();
        panelDetalle.SuspendLayout();
        panelReserva.SuspendLayout();
        panelHistorial.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
        SuspendLayout();

        // TABLE MAIN
        tableMain.Dock        = DockStyle.Fill;
        tableMain.ColumnCount = 3;
        tableMain.RowCount    = 2;
        tableMain.BackColor   = Color.FromArgb(18, 18, 30);
        tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22f));
        tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38f));
        tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40f));
        tableMain.RowStyles.Add(new RowStyle(SizeType.Percent, 75f));
        tableMain.RowStyles.Add(new RowStyle(SizeType.Percent, 25f));
        tableMain.Controls.Add(panelCatalogo,  0, 0);
        tableMain.Controls.Add(panelDetalle,   1, 0);
        tableMain.Controls.Add(panelReserva,   2, 0);
        tableMain.Controls.Add(panelHistorial, 0, 1);
        tableMain.SetColumnSpan(panelHistorial, 3);

        // PANEL CATALOGO — usa TableLayoutPanel interno para que el botón siempre sea visible
        panelCatalogo.Dock      = DockStyle.Fill;
        panelCatalogo.BackColor = Color.FromArgb(28, 28, 45);

        var tableCat = new TableLayoutPanel
        {
            Dock        = DockStyle.Fill,
            ColumnCount = 1,
            RowCount    = 7,
            BackColor   = Color.Transparent,
            Padding     = new Padding(10)
        };
        tableCat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        tableCat.RowStyles.Add(new RowStyle(SizeType.Absolute, 36f));  // lblCatalogo
        tableCat.RowStyles.Add(new RowStyle(SizeType.Absolute, 22f));  // lblBusqueda
        tableCat.RowStyles.Add(new RowStyle(SizeType.Absolute, 34f));  // txtBusqueda
        tableCat.RowStyles.Add(new RowStyle(SizeType.Absolute, 22f));  // lblGenero
        tableCat.RowStyles.Add(new RowStyle(SizeType.Absolute, 34f));  // cmbGenero
        tableCat.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));  // lstPeliculas (se estira)
        tableCat.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));  // btnAgregar (siempre visible)

        lblCatalogo.Text      = "🎬 CARTELERA";
        lblCatalogo.Font      = new Font("Segoe UI", 11f, FontStyle.Bold);
        lblCatalogo.ForeColor = Color.FromArgb(255, 180, 50);
        lblCatalogo.BackColor = Color.Transparent;
        lblCatalogo.Dock      = DockStyle.Fill;

        lblBusqueda.Text      = "Buscar película:";
        lblBusqueda.ForeColor = Color.FromArgb(200, 200, 220);
        lblBusqueda.BackColor = Color.Transparent;
        lblBusqueda.Dock      = DockStyle.Fill;

        txtBusqueda.Dock        = DockStyle.Fill;
        txtBusqueda.BackColor   = Color.FromArgb(45, 45, 70);
        txtBusqueda.ForeColor   = Color.White;
        txtBusqueda.BorderStyle = BorderStyle.FixedSingle;

        lblFiltroGenero.Text      = "Género:";
        lblFiltroGenero.ForeColor = Color.FromArgb(200, 200, 220);
        lblFiltroGenero.BackColor = Color.Transparent;
        lblFiltroGenero.Dock      = DockStyle.Fill;

        cmbGenero.Dock          = DockStyle.Fill;
        cmbGenero.BackColor     = Color.FromArgb(45, 45, 70);
        cmbGenero.ForeColor     = Color.White;
        cmbGenero.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbGenero.FlatStyle     = FlatStyle.Flat;

        lstPeliculas.Dock          = DockStyle.Fill;
        lstPeliculas.BackColor     = Color.FromArgb(35, 35, 55);
        lstPeliculas.ForeColor     = Color.White;
        lstPeliculas.BorderStyle   = BorderStyle.FixedSingle;
        lstPeliculas.Font          = new Font("Segoe UI", 9.5f);
        lstPeliculas.DisplayMember = "Titulo";
        lstPeliculas.ItemHeight    = 20;

        btnAgregarPelicula.Text                      = "➕  Agregar Película";
        btnAgregarPelicula.Dock                      = DockStyle.Fill;
        btnAgregarPelicula.BackColor                 = Color.FromArgb(50, 100, 180);
        btnAgregarPelicula.ForeColor                 = Color.White;
        btnAgregarPelicula.FlatStyle                 = FlatStyle.Flat;
        btnAgregarPelicula.Font                      = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnAgregarPelicula.Cursor                    = Cursors.Hand;
        btnAgregarPelicula.FlatAppearance.BorderSize = 0;
        btnAgregarPelicula.UseVisualStyleBackColor   = false;
        btnAgregarPelicula.Margin                    = new Padding(0, 4, 0, 0);

        tableCat.Controls.Add(lblCatalogo,      0, 0);
        tableCat.Controls.Add(lblBusqueda,      0, 1);
        tableCat.Controls.Add(txtBusqueda,      0, 2);
        tableCat.Controls.Add(lblFiltroGenero,  0, 3);
        tableCat.Controls.Add(cmbGenero,        0, 4);
        tableCat.Controls.Add(lstPeliculas,     0, 5);
        tableCat.Controls.Add(btnAgregarPelicula, 0, 6);
        panelCatalogo.Controls.Add(tableCat);

        // PANEL DETALLE
        panelDetalle.Dock      = DockStyle.Fill;
        panelDetalle.BackColor = Color.FromArgb(22, 22, 38);
        panelDetalle.Padding   = new Padding(14, 10, 14, 10);
        panelDetalle.Controls.AddRange(new Control[] {
            lblDetalleTitulo, lblTitulo,
            lblGeneroDetalle, lblDuracion, lblClasificacion, lblDirector,
            lblSinopsisLabel, lblSinopsis,
            lblHorariosLabel, lblHorarios,
            lblPreciosLabel,  lblPrecioGeneral, lblPrecioVIP
        });

        SetD(lblDetalleTitulo, "📋 DETALLE DE PELÍCULA", new Point(14,12), new Size(340,24),
             new Font("Segoe UI",10f,FontStyle.Bold), Color.FromArgb(255,180,50));
        SetD(lblTitulo, "Seleccione una película", new Point(14,48), new Size(340,36),
             new Font("Segoe UI",13f,FontStyle.Bold), Color.FromArgb(200,220,255));
        SetI(lblGeneroDetalle,  new Point(14, 92));
        SetI(lblDuracion,       new Point(14,114));
        SetI(lblClasificacion,  new Point(14,136));
        SetI(lblDirector,       new Point(14,158));
        SetD(lblSinopsisLabel,"Sinopsis:", new Point(14,190), new Size(340,20),
             new Font("Segoe UI",9f,FontStyle.Bold), Color.FromArgb(200,200,220));
        SetD(lblSinopsis, "", new Point(14,212), new Size(340,70),
             new Font("Segoe UI",9f), Color.FromArgb(180,190,210));
        SetD(lblHorariosLabel,"🕐 Horarios disponibles:", new Point(14,292), new Size(340,20),
             new Font("Segoe UI",9f,FontStyle.Bold), Color.FromArgb(200,200,220));
        SetD(lblHorarios, "", new Point(14,314), new Size(340,25),
             new Font("Segoe UI",9.5f,FontStyle.Bold), Color.FromArgb(100,220,150));
        SetD(lblPreciosLabel,"💰 Precios:", new Point(14,352), new Size(200,20),
             new Font("Segoe UI",9f,FontStyle.Bold), Color.FromArgb(200,200,220));
        SetI(lblPrecioGeneral, new Point(14,374));
        SetD(lblPrecioVIP, "", new Point(14,396), new Size(340,22),
             new Font("Segoe UI",9f), Color.FromArgb(255,215,0));

        // PANEL RESERVA
        panelReserva.Dock      = DockStyle.Fill;
        panelReserva.BackColor = Color.FromArgb(22, 22, 38);
        panelReserva.Padding   = new Padding(14, 10, 14, 10);
        panelReserva.Controls.AddRange(new Control[] {
            lblReservaTitulo, lblNombreLabel, txtNombreCliente,
            lblHorarioLabel, cmbHorario, lblAsientoLabel,
            rbGeneral, rbVIP, lblCantidadLabel, nudCantidad,
            lblTotalPreview, btnReservar, btnLimpiar
        });

        SetD(lblReservaTitulo,"🎟️  RESERVAR BOLETOS", new Point(14,12), new Size(360,24),
             new Font("Segoe UI",10f,FontStyle.Bold), Color.FromArgb(255,180,50));
        SetD(lblNombreLabel,"Nombre del cliente:", new Point(14,50), new Size(200,20),
             new Font("Segoe UI",9f), Color.FromArgb(200,200,220));

        txtNombreCliente.Location    = new Point(14, 72);
        txtNombreCliente.Size        = new Size(360, 27);
        txtNombreCliente.BackColor   = Color.FromArgb(45, 45, 70);
        txtNombreCliente.ForeColor   = Color.White;
        txtNombreCliente.BorderStyle = BorderStyle.FixedSingle;
        txtNombreCliente.Anchor      = AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;

        SetD(lblHorarioLabel,"Horario:", new Point(14,114), new Size(120,20),
             new Font("Segoe UI",9f), Color.FromArgb(200,200,220));

        cmbHorario.Location      = new Point(14, 136);
        cmbHorario.Size          = new Size(360, 27);
        cmbHorario.BackColor     = Color.FromArgb(45, 45, 70);
        cmbHorario.ForeColor     = Color.White;
        cmbHorario.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHorario.Enabled       = false;
        cmbHorario.Anchor        = AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;

        SetD(lblAsientoLabel,"Tipo de asiento:", new Point(14,178), new Size(200,20),
             new Font("Segoe UI",9f), Color.FromArgb(200,200,220));

        rbGeneral.Text = "General"; rbGeneral.Location = new Point(14,200);
        rbGeneral.Size = new Size(110,25); rbGeneral.Checked = true;
        rbGeneral.ForeColor = Color.White; rbGeneral.BackColor = Color.Transparent;
        rbGeneral.UseVisualStyleBackColor = false;

        rbVIP.Text = "VIP (Preferencial)"; rbVIP.Location = new Point(134,200);
        rbVIP.Size = new Size(180,25);
        rbVIP.ForeColor = Color.FromArgb(255,215,0); rbVIP.BackColor = Color.Transparent;
        rbVIP.UseVisualStyleBackColor = false;

        SetD(lblCantidadLabel,"Cantidad de boletos:", new Point(14,238), new Size(200,20),
             new Font("Segoe UI",9f), Color.FromArgb(200,200,220));

        nudCantidad.Location  = new Point(14,260); nudCantidad.Size = new Size(100,27);
        nudCantidad.BackColor = Color.FromArgb(45,45,70); nudCantidad.ForeColor = Color.White;
        nudCantidad.Minimum = 1; nudCantidad.Maximum = 10; nudCantidad.Value = 1;

        SetD(lblTotalPreview,"Total estimado: —", new Point(14,302), new Size(360,36),
             new Font("Segoe UI",12f,FontStyle.Bold), Color.FromArgb(80,220,120));
        lblTotalPreview.Anchor = AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;

        btnReservar.Text = "✅  CONFIRMAR RESERVA"; btnReservar.Location = new Point(14,352);
        btnReservar.Size = new Size(230,42); btnReservar.BackColor = Color.FromArgb(40,160,80);
        btnReservar.ForeColor = Color.White; btnReservar.FlatStyle = FlatStyle.Flat;
        btnReservar.Font = new Font("Segoe UI",10f,FontStyle.Bold);
        btnReservar.Cursor = Cursors.Hand; btnReservar.FlatAppearance.BorderSize = 0;
        btnReservar.UseVisualStyleBackColor = false;

        btnLimpiar.Text = "🔄 Limpiar"; btnLimpiar.Location = new Point(258,352);
        btnLimpiar.Size = new Size(116,42); btnLimpiar.BackColor = Color.FromArgb(80,80,120);
        btnLimpiar.ForeColor = Color.White; btnLimpiar.FlatStyle = FlatStyle.Flat;
        btnLimpiar.Cursor = Cursors.Hand; btnLimpiar.FlatAppearance.BorderSize = 0;
        btnLimpiar.UseVisualStyleBackColor = false;

        // PANEL HISTORIAL
        panelHistorial.Dock      = DockStyle.Fill;
        panelHistorial.BackColor = Color.FromArgb(20, 20, 36);
        panelHistorial.Padding   = new Padding(10, 8, 10, 8);
        panelHistorial.Controls.AddRange(new Control[] { lblHistorialTitulo, lstReservas });

        SetD(lblHistorialTitulo,"📜  HISTORIAL DE RESERVAS (sesión actual)",
             new Point(10,8), new Size(700,24),
             new Font("Segoe UI",10f,FontStyle.Bold), Color.FromArgb(255,180,50));
        lblHistorialTitulo.Anchor = AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;

        lstReservas.Location    = new Point(10,38);
        lstReservas.Size        = new Size(960,120);
        lstReservas.BackColor   = Color.FromArgb(30,30,50);
        lstReservas.ForeColor   = Color.FromArgb(180,220,180);
        lstReservas.Font        = new Font("Consolas",9f);
        lstReservas.BorderStyle = BorderStyle.FixedSingle;
        lstReservas.ItemHeight  = 18;
        lstReservas.Anchor      = AnchorStyles.Top|AnchorStyles.Left|
                                   AnchorStyles.Right|AnchorStyles.Bottom;

        // FORM
        AutoScaleDimensions = new SizeF(7f, 15f);
        AutoScaleMode       = AutoScaleMode.Font;
        BackColor           = Color.FromArgb(18, 18, 30);
        ClientSize          = new Size(1100, 760);
        MinimumSize         = new Size(900, 650);
        Font                = new Font("Segoe UI", 9f);
        ForeColor           = Color.White;
        StartPosition       = FormStartPosition.CenterScreen;
        Text                = "🎬 Sistema de Cine — CineApp";
        Controls.Add(tableMain);

        tableMain.ResumeLayout(false);
        panelCatalogo.ResumeLayout(false);
        panelDetalle.ResumeLayout(false);
        panelReserva.ResumeLayout(false);
        panelHistorial.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
        ResumeLayout(false);
    }

    private static void SetD(Label l, string text, Point loc, Size size, Font font, Color color)
    {
        l.Text = text; l.Location = loc; l.Size = size; l.Font = font;
        l.ForeColor = color; l.BackColor = Color.Transparent; l.AutoSize = false;
    }
    private static void SetI(Label l, Point loc)
    {
        l.AutoSize = false; l.BackColor = Color.Transparent;
        l.ForeColor = Color.FromArgb(200,200,220);
        l.Location = loc; l.Size = new Size(340,20);
    }

    #endregion

    private TableLayoutPanel  tableMain;
    private Panel             panelCatalogo;
    private Panel             panelDetalle;
    private Panel             panelReserva;
    private Panel             panelHistorial;
    private Label             lblCatalogo;
    private Label             lblBusqueda;
    private TextBox           txtBusqueda;
    private Label             lblFiltroGenero;
    private ComboBox          cmbGenero;
    private ListBox           lstPeliculas;
    private Button            btnAgregarPelicula;
    private Label             lblDetalleTitulo;
    private Label             lblTitulo;
    private Label             lblGeneroDetalle;
    private Label             lblDuracion;
    private Label             lblClasificacion;
    private Label             lblDirector;
    private Label             lblSinopsisLabel;
    private Label             lblSinopsis;
    private Label             lblHorariosLabel;
    private Label             lblHorarios;
    private Label             lblPreciosLabel;
    private Label             lblPrecioGeneral;
    private Label             lblPrecioVIP;
    private Label             lblReservaTitulo;
    private Label             lblNombreLabel;
    private TextBox           txtNombreCliente;
    private Label             lblHorarioLabel;
    private ComboBox          cmbHorario;
    private Label             lblAsientoLabel;
    private RadioButton       rbGeneral;
    private RadioButton       rbVIP;
    private Label             lblCantidadLabel;
    private NumericUpDown     nudCantidad;
    private Label             lblTotalPreview;
    private Button            btnReservar;
    private Button            btnLimpiar;
    private Label             lblHistorialTitulo;
    private ListBox           lstReservas;
}
