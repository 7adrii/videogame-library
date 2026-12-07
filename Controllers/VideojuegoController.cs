using DTOs;
using Microsoft.AspNetCore.Mvc;
using Models;
using Service;

namespace Controllers;

[Route("api/[controller]")]
[ApiController]
public class VideojuegoController : ControllerBase {
    private readonly IVideojuegoService _videojuegoService;

    public VideojuegoController(IVideojuegoService videojuegoService) {
        _videojuegoService = videojuegoService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Videojuego>>> GetVideojuegos() {
        try {
            return Ok(await _videojuegoService.GetAllAsync());
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }   
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Videojuego>> GetVideojuego(int id) {
        try {
            var videojuego = await _videojuegoService.GetByIdAsync(id);
            if(videojuego == null) {
                return NotFound();
            }

            return Ok(videojuego);
        } catch (ArgumentException ex) {
            return BadRequest(ex.Message);
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<Videojuego>> CreateVideojuego(VideojuegoDTO videojuegoDto) {
        try {
            var videojuego = new Videojuego {
                Nombre = videojuegoDto.Nombre,
                Metacritic = videojuegoDto.Metacritic,
                PrecioSalida = videojuegoDto.PrecioSalida,
                TieneMultijugador = videojuegoDto.TieneMultijugador,
                FechaLanzamiento = videojuegoDto.FechaLanzamiento,
                EstudioId = videojuegoDto.EstudioId,
                GeneroId = videojuegoDto.GeneroId
            };

            await _videojuegoService.AddAsync(videojuego);
            return CreatedAtAction(nameof(GetVideojuego), new { id = videojuego.Id }, videojuego);
        } catch (ArgumentException ex) {
            return BadRequest(ex.Message);
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateVideojuego(int id, VideojuegoDTO updateVideojuego) {
        try {
            var existingVideojuego = await _videojuegoService.GetByIdAsync(id);
            if(existingVideojuego == null) {
                return NotFound();
            }

            existingVideojuego.Nombre = updateVideojuego.Nombre;
            existingVideojuego.Metacritic = updateVideojuego.Metacritic;
            existingVideojuego.PrecioSalida = updateVideojuego.PrecioSalida;
            existingVideojuego.TieneMultijugador = updateVideojuego.TieneMultijugador;
            existingVideojuego.FechaLanzamiento = updateVideojuego.FechaLanzamiento;
            existingVideojuego.EstudioId = updateVideojuego.EstudioId;
            existingVideojuego.GeneroId = updateVideojuego.GeneroId;

            await _videojuegoService.UpdateAsync(existingVideojuego);
            return NoContent();
        } catch (ArgumentException ex) {
            return BadRequest(ex.Message);
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteVideojuego(int id) {
        try {
            var videojuego = await _videojuegoService.GetByIdAsync(id);
            if(videojuego == null) {
                return NotFound();
            }

            await _videojuegoService.DeleteAsync(id);
            return NoContent();
        } catch (ArgumentException ex) {
            return BadRequest(ex.Message);
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
    }

    // Filtros

    [HttpGet("buscar")]
    public async Task<ActionResult<List<Videojuego>>> Buscar(string? nombre, int? metacriticMin, string? sortBy, string? order) {
        try {
            return Ok(await _videojuegoService.BuscarAsync(nombre, metacriticMin, sortBy, order));
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("estudio/{estudioId}")]
    public async Task<ActionResult<List<Videojuego>>> GetByEstudio(int estudioId) {
        try {
            return Ok(await _videojuegoService.GetByEstudioAsync(estudioId));
        } catch(ArgumentException ex) {
            return BadRequest(ex.Message);
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("genero/{generoId}")]
    public async Task<ActionResult<List<Videojuego>>> GetByGenero(int generoId) {
        try {
            return Ok(await _videojuegoService.GetByGeneroAsync(generoId));
        } catch(ArgumentException ex) {
            return BadRequest(ex.Message);
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
    }

    // Estadisticas

    [HttpGet("estadisticas/media-metacritic")]
    public async Task<ActionResult<double>> GetMediaMetacritic() {
        try {
            return Ok(await _videojuegoService.GetMediaMetacriticAsync());
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("estadisticas/precio-maximo")]
    public async Task<ActionResult<decimal>> GetPrecioMaximo() {
        try {
            return Ok(await _videojuegoService.GetPrecioMaximoAsync());
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
    }
}