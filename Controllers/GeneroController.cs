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
        return Ok(await _generoService.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Genero>> GetGenero(int id) {
        var genero = await _generoService.GetByIdAsync(id);
        if(genero == null) {
            return NotFound();
        }

        return Ok(genero);
    }

    [HttpPost]
    public async Task<ActionResult<Genero>> CreateGenero(GeneroDTO generoDto) {
        var genero = new Genero {
            Nombre = generoDto.Nombre
        };
        await _generoService.AddAsync(genero);
        return CreatedAtAction(nameof(GetGenero), new { id = genero.Id }, genero);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateGenero(int id, GeneroDTO updateGenero) {
        var existingGenero = await _generoService.GetByIdAsync(id);
        if(existingGenero == null) {
            return NotFound();
        }

        existingGenero.Nombre = updateGenero.Nombre;
        await _generoService.UpdateAsync(existingGenero);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGenero(int id) {
        var genero = await _generoService.GetByIdAsync(id);
        if(genero == null) {
            return NotFound();
        }

        await _generoService.DeleteAsync(id);
        return NoContent();
    }
}