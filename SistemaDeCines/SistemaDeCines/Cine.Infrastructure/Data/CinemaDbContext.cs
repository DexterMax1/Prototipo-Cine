using System.Collections.Generic;
using SistemaDeCines.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace SistemaDeCines.Infrastructure.Data;
public class CinemaDbContext : DbContext
{
    public CinemaDbContext(
        DbContextOptions<CinemaDbContext> options)
    : base(options)
    {
    }

    public DbSet<Cine> Cines { get; set; }

    public DbSet<Sala> Salas { get; set; }

    public DbSet<Pelicula> Peliculas { get; set; }

    public DbSet<Protagonista> Protagonistas { get; set; }

    public DbSet<Pase> Pases { get; set; }

    public DbSet<Tarifa> Tarifas { get; set; }
}