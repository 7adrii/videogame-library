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
        try {
            return Ok(await _consolaService.GetAllAsync());
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }   
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Consola>> GetConsola(int id) {
        try {
            var consola = await _consolaService.GetByIdAsync(id);
            if(consola == null) {
                return NotFound();
            }

            return Ok(consola);
        } catch (ArgumentException ex) {
            return BadRequest(ex.Message);
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<Consola>> CreateConsola(ConsolaDTO consolaDto) {
        try {
            var consola = new Consola {
                Nombre = consolaDto.Nombre,
                Fabricante = consolaDto.Fabricante
            };

            await _consolaService.AddAsync(consola);
            return CreatedAtAction(nameof(GetConsola), new { id = consola.Id }, consola);
        } catch (ArgumentException ex) {
            return BadRequest(ex.Message);
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }        
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateConsola(int id, ConsolaDTO updatedConsola) {
        try {
            var existingConsola = await _consolaService.GetByIdAsync(id);
            if(existingConsola == null) {
                return NotFound();
            }

            existingConsola.Nombre = updatedConsola.Nombre;
            existingConsola.Fabricante = updatedConsola.Fabricante;

            await _consolaService.UpdateAsync(existingConsola);
            return NoContent();
        } catch (ArgumentException ex) {
            return BadRequest(ex.Message);
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteConsola(int id) {
        try {
            var consola = await _consolaService.GetByIdAsync(id);
            if (consola == null) {
                return NotFound();
            }

            await _consolaService.DeleteAsync(id);
            return NoContent();
        } catch (ArgumentException ex) {
            return BadRequest(ex.Message);
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
    }
}