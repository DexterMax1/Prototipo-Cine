using SistemaDeCines.Application.DTOs;

namespace SistemaDeCines.Application.Interfaces;

public interface IPeliculaService
{
    Task<List<PeliculaDto>> ObtenerPeliculas();
}