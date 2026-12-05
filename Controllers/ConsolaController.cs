using Microsoft.AspNetCore.Mvc;
using Models;
using Service;
using DTOs;

namespace Controllers;

[Route("api/[controller]")]
[ApiController]
public class ConsolaController : ControllerBase {
    private readonly IConsolaService _consolaService;

    public ConsolaController(IConsolaService consolaService) {
        _consolaService = consolaService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Consola>>> GetConsolas() {
        return Ok(await _consolaService.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Consola>> GetConsola(int id) {
        var consola = await _consolaService.GetByIdAsync(id);
        if(consola == null) {
            return NotFound();
        }

        return Ok(consola);
    }

    [HttpPost]
    public async Task<ActionResult<Consola>> CreateConsola(ConsolaDTO consolaDto) {
        var consola = new Consola {
            Nombre = consolaDto.Nombre,
            Fabricante = consolaDto.Fabricante
        };
        await _consolaService.AddAsync(consola);
        return CreatedAtAction(nameof(GetConsola), new { id = consola.Id }, consola);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateConsola(int id, ConsolaDTO updatedConsola) {
        var existingConsola = await _consolaService.GetByIdAsync(id);
        if(existingConsola == null) {
            return NotFound();
        }

        existingConsola.Nombre = updatedConsola.Nombre;
        existingConsola.Fabricante = updatedConsola.Fabricante;

        await _consolaService.UpdateAsync(existingConsola);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteConsola(int id) {
        var consola = await _consolaService.GetByIdAsync(id);
        if (consola == null) {
            return NotFound();
        }

        await _consolaService.DeleteAsync(id);
        return NoContent();
    }
}