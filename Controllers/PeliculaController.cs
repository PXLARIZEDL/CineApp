using CineApp.Models;
using CineApp.Services;

namespace CineApp.Controllers;

public class PeliculaController
{
    private readonly PeliculaService _service;
    public PeliculaController(PeliculaService service) => _service = service;

    public List<Pelicula> ObtenerTodasLasPeliculas() => _service.ObtenerTodas();
    public List<Pelicula> BuscarPeliculas(string texto) => _service.BuscarPorTitulo(texto);
    public List<Pelicula> FiltrarPorGenero(string genero) => _service.FiltrarPorGenero(genero);

    public List<string> ObtenerGenerosDisponibles()
    {
        var generos = new List<string> { "Todos" };
        foreach (var p in _service.ObtenerTodas())
            if (!generos.Contains(p.Genero))
                generos.Add(p.Genero);
        return generos;
    }

    public void AgregarPelicula(Pelicula p) => _service.Agregar(p);
}
