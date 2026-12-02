

namespace SistemaDeCines.Domain.Entities;
public class Pase
{
    public int Id { get; set; }

    public TimeSpan Hora { get; set; }

    public int SalaId { get; set; }

    public Sala Sala { get; set; }

    public int PeliculaId { get; set; }

    public Pelicula Pelicula { get; set; }
}