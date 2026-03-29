namespace CineApp.Models;

public class Pelicula
{
    public int          Id            { get; set; }
    public string       Titulo        { get; set; } = "";
    public string       Genero        { get; set; } = "";
    public int          Duracion      { get; set; }
    public string       Clasificacion { get; set; } = "";
    public string       Director      { get; set; } = "";
    public string       Sinopsis      { get; set; } = "";
    public List<string> Horarios      { get; set; } = new();
    public decimal      Precio        { get; set; }
    public decimal      PrecioVIP     { get; set; }

    public string DuracionFormateada => $"{Duracion / 60}h {Duracion % 60}min";
    public string HorariosTexto      => string.Join(" | ", Horarios);
    public override string ToString() => Titulo;
}
