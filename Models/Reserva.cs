namespace CineApp.Models;

public class Reserva
{
    public int      Id              { get; set; }
    public Pelicula Pelicula        { get; set; } = new();
    public string   NombreCliente   { get; set; } = "";
    public string   HorarioElegido  { get; set; } = "";
    public string   TipoAsiento     { get; set; } = "";
    public int      CantidadBoletos { get; set; }
    public DateTime FechaReserva    { get; set; }

    public decimal TotalAPagar
    {
        get
        {
            decimal precio = TipoAsiento == "VIP" ? Pelicula.PrecioVIP : Pelicula.Precio;
            return precio * CantidadBoletos;
        }
    }

    public string ResumenReserva =>
        $"[#{Id:D4}]  {Pelicula.Titulo,-28}  {HorarioElegido}  |  " +
        $"{TipoAsiento,-8} x{CantidadBoletos}  |  RD${TotalAPagar:N2}  |  {NombreCliente}";
}
