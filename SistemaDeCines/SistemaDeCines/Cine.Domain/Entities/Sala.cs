
namespace SistemaDeCines.Domain.Entities;
public class Sala
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public int CineId { get; set; }

    public Cine Cine { get; set; }

    public ICollection<Pase> Pases { get; set; }
        = new List<Pase>();
}
