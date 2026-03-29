using CineApp.Models;

namespace CineApp.Services;

public class ReservaService
{
    private readonly List<Reserva> _reservas = new();
    private int _contador = 1;

    public Reserva CrearReserva(Pelicula pelicula, string nombreCliente, string horario, string tipoAsiento, int cantidad)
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
        return reserva;
    }

    public decimal CalcularTotal(Pelicula p, string tipo, int cantidad) =>
        (tipo == "VIP" ? p.PrecioVIP : p.Precio) * cantidad;

    public string GenerarConfirmacion(Reserva r) =>
        $"RESERVA CONFIRMADA\n\n" +
        $"Pelicula:  {r.Pelicula.Titulo}\n" +
        $"Cliente:   {r.NombreCliente}\n" +
        $"Horario:   {r.HorarioElegido}\n" +
        $"Asiento:   {r.TipoAsiento}\n" +
        $"Boletos:   {r.CantidadBoletos}\n" +
        $"Total:     RD${r.TotalAPagar:N2}\n" +
        $"Codigo:    #{r.Id:D4}";
}
