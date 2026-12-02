namespace SistemaDeCines.Domain.Entities;
public class Protagonista
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public int PeliculaId { get; set; }

    public Pelicula Pelicula { get; set; }
}