using CineApp.Models;

namespace CineApp.Services;

public class FacturaService
{
    private int _contador = 1;

    public Factura GenerarFactura(Reserva reserva)
    {
        return new Factura
        {
            NumeroFactura = _contador++,
            Reserva       = reserva,
            FechaEmision  = DateTime.Now
        };
    }
}
