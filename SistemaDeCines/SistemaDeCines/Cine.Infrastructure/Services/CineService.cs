using SistemaDeCines.Application.Interfaces;
using SistemaDeCines.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using SistemaDeCines.Application.DTOs;

namespace SistemaDeCines.Infrastructure.Services;

public class PeliculaService : IPeliculaService
{
    private readonly CinemaDbContext _context;

    public PeliculaService(CinemaDbContext context)
    {
        _context = context;
    }

    public async Task<List<PeliculaDto>> ObtenerPeliculas()
    {
        return await _context.Peliculas
            .Select(x => new PeliculaDto
            {
                Id = x.Id,
                Titulo = x.Titulo,
                Director = x.Director,
                Genero = x.Genero,
                Clasificacion = x.Clasificacion
            })
            .ToListAsync();
    }
}
