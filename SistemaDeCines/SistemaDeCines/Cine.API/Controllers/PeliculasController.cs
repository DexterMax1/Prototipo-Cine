using SistemaDeCines.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace SistemaDeCines.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PeliculasController : ControllerBase
{
    private readonly IPeliculaService _service;

    public PeliculasController(IPeliculaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _service.ObtenerPeliculas());
    }
}