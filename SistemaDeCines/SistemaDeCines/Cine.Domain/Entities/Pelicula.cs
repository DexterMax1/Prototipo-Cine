
namespace SistemaDeCines.Domain.Entities;
public class Pelicula
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Director { get; set; } = string.Empty;

    public string Genero { get; set; } = string.Empty;

    public string Clasificacion { get; set; } = string.Empty;

    public ICollection<Protagonista> Protagonistas { get; set; }
        = new List<Protagonista>();

    public ICollection<Pase> Pases { get; set; }
        = new List<Pase>();
}