using SistemaDeCines.Application.DTOs;

namespace SistemaDeCines.Application.Interfaces;

public interface ICineService
{
    Task<List<CineDto>> ObtenerTodos();
}