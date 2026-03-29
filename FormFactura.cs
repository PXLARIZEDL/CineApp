using System.Drawing.Printing;
using CineApp.Models;

namespace CineApp;

public class FormFactura : Form
{
    private readonly Factura       _factura;
    private readonly PrintDocument _printDoc;
    private RichTextBox  rtbFactura  = null!;
    private Button       btnImprimir = null!;
    private Button       btnCerrar   = null!;

    public FormFactura(Factura factura)
    {
        _factura  = factura;
        _printDoc = new PrintDocument();
        _printDoc.PrintPage += OnPrintPage;
        BuildUI();
        rtbFactura.Text = GenerarTexto();
    }

    private void BuildUI()
    {
        Text            = $"Factura #{_factura.NumeroFactura:D4}";
        Size            = new Size(480, 620);
        MinimumSize     = new Size(400, 500);
        StartPosition   = FormStartPosition.CenterParent;
        BackColor       = Color.FromArgb(22, 22, 38);
        ForeColor       = Color.White;
        Font            = new Font("Segoe UI", 9f);
        FormBorderStyle = FormBorderStyle.Sizable;

        rtbFactura = new RichTextBox
        {
            Dock        = DockStyle.Fill,
            BackColor   = Color.FromArgb(240, 240, 245),
            ForeColor   = Color.Black,
            Font        = new Font("Courier New", 10f),
            ReadOnly    = true,
            BorderStyle = BorderStyle.None,
            Padding     = new Padding(16)
        };

        var panelBotones = new Panel
        {
            Dock      = DockStyle.Bottom,
            Height    = 56,
            BackColor = Color.FromArgb(28, 28, 45),
            Padding   = new Padding(12, 8, 12, 8)
        };

        btnImprimir = new Button
        {
            Text      = "Imprimir",
            Size      = new Size(110, 36),
            Location  = new Point(12, 8),
            BackColor = Color.FromArgb(50, 100, 180),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor    = Cursors.Hand
        };
        btnImprimir.FlatAppearance.BorderSize = 0;
        btnImprimir.UseVisualStyleBackColor   = false;
        btnImprimir.Click += (s, e) =>
        {
            var dlg = new PrintDialog { Document = _printDoc };
            if (dlg.ShowDialog() == DialogResult.OK)
                _printDoc.Print();
        };

        btnCerrar = new Button
        {
            Text      = "Cerrar",
            Size      = new Size(90, 36),
            Location  = new Point(132, 8),
            BackColor = Color.FromArgb(80, 80, 120),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor    = Cursors.Hand
        };
        btnCerrar.FlatAppearance.BorderSize = 0;
        btnCerrar.UseVisualStyleBackColor   = false;
        btnCerrar.Click += (s, e) => Close();

        panelBotones.Controls.Add(btnImprimir);
        panelBotones.Controls.Add(btnCerrar);
        Controls.Add(rtbFactura);
        Controls.Add(panelBotones);
    }

    private string GenerarTexto()
    {
        var r = _factura.Reserva;
        var f = _factura;
        string linea  = new string('-', 44);
        string lineaD = new string('=', 44);

        return
            $"{lineaD}\n" +
            $"  {f.NombreCine}\n" +
            $"  {f.RNC}\n" +
            $"{lineaD}\n\n" +
            $"  FACTURA No:  {f.NumeroFactura:D4}\n" +
            $"  FECHA:       {f.FechaEmision:dd/MM/yyyy  HH:mm}\n\n" +
            $"{linea}\n" +
            $"  CLIENTE:     {r.NombreCliente}\n" +
            $"{linea}\n\n" +
            $"  PELICULA:    {r.Pelicula.Titulo}\n" +
            $"  GENERO:      {r.Pelicula.Genero}\n" +
            $"  DIRECTOR:    {r.Pelicula.Director}\n" +
            $"  HORARIO:     {r.HorarioElegido}\n" +
            $"  ASIENTO:     {r.TipoAsiento}\n\n" +
            $"{linea}\n" +
            $"  CANT   DESCRIPCION              PRECIO\n" +
            $"{linea}\n" +
            $"  {r.CantidadBoletos,2}     Boleto {r.TipoAsiento,-16}  " +
            $"RD${(r.TipoAsiento == "VIP" ? r.Pelicula.PrecioVIP : r.Pelicula.Precio):N2}\n\n" +
            $"{linea}\n" +
            $"  SUBTOTAL:             RD${f.Subtotal,10:N2}\n" +
            $"  ITBIS (18%):          RD${f.Impuesto,10:N2}\n" +
            $"{linea}\n" +
            $"  TOTAL A PAGAR:        RD${f.Total,10:N2}\n" +
            $"{lineaD}\n\n" +
            $"  Codigo reserva: #{r.Id:D4}\n\n" +
            $"  Gracias por su preferencia!\n" +
            $"  Disfrute la funcion.\n" +
            $"{lineaD}\n";
    }

    private void OnPrintPage(object sender, PrintPageEventArgs e)
    {
        if (e.Graphics is null) return;
        var fuente = new Font("Courier New", 10f);
        float x = 60f, y = 40f;
        float lineH = fuente.GetHeight(e.Graphics) + 2f;
        foreach (string linea in GenerarTexto().Split('\n'))
        {
            e.Graphics.DrawString(linea, fuente, Brushes.Black, x, y);
            y += lineH;
        }
        e.HasMorePages = false;
        fuente.Dispose();
    }
}
