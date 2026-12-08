using Microsoft.AspNetCore.Mvc;
using Models;
using Service;
using DTOs;

namespace Controllers;

[Route("api/[controller]")]
[ApiController]
public class GeneroController : ControllerBase {
    private readonly IGeneroService _generoService;

    public GeneroController(IGeneroService generoService) {
        _generoService = generoService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Genero>>> GetGeneros() {
        try {
            return Ok(await _generoService.GetAllAsync());
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }     
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Genero>> GetGenero(int id) {
        try {
            var genero = await _generoService.GetByIdAsync(id);
            if(genero == null) {
                return NotFound();
            }

            return Ok(genero);
        } catch (ArgumentException ex) {
            return BadRequest(ex.Message);
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<Genero>> CreateGenero(GeneroDTO generoDto) {
        try {
            var genero = new Genero {
                Nombre = generoDto.Nombre
            };

            await _generoService.AddAsync(genero);
            return CreatedAtAction(nameof(GetGenero), new { id = genero.Id }, genero);
        } catch (ArgumentException ex) {
            return BadRequest(ex.Message);
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateGenero(int id, GeneroDTO updateGenero) {
        try {
            var existingGenero = await _generoService.GetByIdAsync(id);
            if(existingGenero == null) {
                return NotFound();
            }

            existingGenero.Nombre = updateGenero.Nombre;
            await _generoService.UpdateAsync(existingGenero);
            return NoContent();
        } catch (ArgumentException ex) {
            return BadRequest(ex.Message);
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGenero(int id) {
        try {
            var genero = await _generoService.GetByIdAsync(id);
            if(genero == null) {
                return NotFound();
            }

            await _generoService.DeleteAsync(id);
            return NoContent();
        } catch (ArgumentException ex) {
            return BadRequest(ex.Message);
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
        
    }
}