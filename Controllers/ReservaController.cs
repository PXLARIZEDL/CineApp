using CineApp.Models;
using CineApp.Services;

namespace CineApp.Controllers;

public class ReservaController
{
    private readonly ReservaService _reservaService;
    private readonly FacturaService _facturaService;

    public ReservaController(ReservaService reservaService)
    {
        _reservaService = reservaService;
        _facturaService = new FacturaService();
    }

    public ResultadoReserva ProcesarReserva(
        Pelicula pelicula, string nombreCliente, string horario,
        string tipoAsiento, int cantidadBoletos)
    {
        try
        {
            var reserva = _reservaService.CrearReserva(pelicula, nombreCliente,
                              horario, tipoAsiento, cantidadBoletos);
            var factura = _facturaService.GenerarFactura(reserva);
            return new ResultadoReserva
            {
                Exitoso = true,
                Reserva = reserva,
                Factura = factura,
                Mensaje = _reservaService.GenerarConfirmacion(reserva)
            };
        }
        catch (ArgumentException ex)
        { return new ResultadoReserva { Exitoso = false, Mensaje = $"{ex.Message}" }; }
        catch (Exception ex)
        { return new ResultadoReserva { Exitoso = false, Mensaje = $"{ex.Message}" }; }
    }

    public decimal CalcularPreviewTotal(Pelicula pelicula, string tipoAsiento, int cantidad) =>
        _reservaService.CalcularTotal(pelicula, tipoAsiento, cantidad);
}

public class ResultadoReserva
{
    public bool     Exitoso { get; init; }
    public string   Mensaje { get; init; } = "";
    public Reserva? Reserva { get; init; }
    public Factura? Factura { get; init; }
}
