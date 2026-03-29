using System.Text.Json;
using CineApp.Models;

namespace CineApp.Services;

public class PeliculaService
{
    private readonly string _rutaArchivo;
    private static readonly JsonSerializerOptions _opts = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public PeliculaService()
    {
        // Sube tres niveles desde bin\Debug\net9.0-windows\ hasta la raiz del proyecto
        string baseDir = AppContext.BaseDirectory;
        string raizProyecto = Path.GetFullPath(Path.Combine(baseDir, "..", "..", ".."));
        _rutaArchivo = Path.Combine(raizProyecto, "Data", "peliculas.json");

        // Si no existe en el proyecto, usa el de bin como respaldo
        if (!File.Exists(_rutaArchivo))
            _rutaArchivo = Path.Combine(baseDir, "Data", "peliculas.json");
    }

    public List<Pelicula> ObtenerTodas()
    {
        if (!File.Exists(_rutaArchivo))
            throw new FileNotFoundException($"No se encontro el archivo:\n{_rutaArchivo}");
        string json = File.ReadAllText(_rutaArchivo);
        return JsonSerializer.Deserialize<List<Pelicula>>(json, _opts) ?? new();
    }

    public Pelicula? ObtenerPorId(int id) => ObtenerTodas().Find(p => p.Id == id);

    public List<Pelicula> BuscarPorTitulo(string texto)
    {
        var todas = ObtenerTodas();
        if (string.IsNullOrWhiteSpace(texto)) return todas;
        return todas.FindAll(p => p.Titulo.Contains(texto, StringComparison.OrdinalIgnoreCase));
    }

    public List<Pelicula> FiltrarPorGenero(string genero)
    {
        var todas = ObtenerTodas();
        if (string.IsNullOrWhiteSpace(genero) || genero == "Todos") return todas;
        return todas.FindAll(p => p.Genero.Contains(genero, StringComparison.OrdinalIgnoreCase));
    }

    public void Agregar(Pelicula nueva)
    {
        var todas = ObtenerTodas();
        nueva.Id = todas.Count > 0 ? todas.Max(p => p.Id) + 1 : 1;
        todas.Add(nueva);
        File.WriteAllText(_rutaArchivo, JsonSerializer.Serialize(todas, _opts));
    }
}
