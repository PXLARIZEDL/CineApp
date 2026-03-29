namespace CineApp.Models;

public class Factura
{
    public int      NumeroFactura { get; set; }
    public Reserva  Reserva       { get; set; } = new();
    public DateTime FechaEmision  { get; set; } = DateTime.Now;
    public string   NombreCine    { get; set; } = "CineApp - Sistema de Cine";
    public string   RNC           { get; set; } = "RNC: 000-000000-0";

    public decimal Subtotal => Reserva.TotalAPagar;
    public decimal Impuesto => Math.Round(Subtotal * 0.18m, 2);
    public decimal Total    => Subtotal + Impuesto;
}
