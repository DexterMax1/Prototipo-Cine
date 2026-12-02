namespace SistemaDeCines.Domain.Entities;
public class Tarifa
{
    public int Id { get; set; }

    public string Dia { get; set; } = string.Empty;

    public decimal Precio { get; set; }

    public int CineId { get; set; }

    public Cine Cine { get; set; }
}