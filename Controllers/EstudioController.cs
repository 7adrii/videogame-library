using DTOs;
using Microsoft.AspNetCore.Mvc;
using Models;
using Service;

namespace Controllers;

[Route("api/[controller]")]
[ApiController]

public class EstudioController : ControllerBase {
    private readonly IEstudioService _estudioService;

    public EstudioController(IEstudioService estudioService) {
        _estudioService = estudioService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Estudio>>> GetEstudios() {
        try {
            var estudios = await _estudioService.GetAllAsync();
            return Ok(estudios);
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
        
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Estudio>> GetEstudio(int id) {
        try {
            var estudio = await _estudioService.GetByIdAsync(id);
            if(estudio == null) {
                return NotFound();
            }
            return Ok(estudio);
        } catch (ArgumentException ex) {
            return BadRequest(ex.Message);
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<Estudio>> CreateEstudio(EstudioDTO estudioDto) {
        try {
            var estudio = new Estudio {
                Nombre = estudioDto.Nombre,
                Pais = estudioDto.Pais,
                Independiente = estudioDto.Independiente
            };

            await _estudioService.AddAsync(estudio);
            return CreatedAtAction(nameof(GetEstudio), new { id = estudio.Id }, estudio);
        } catch (ArgumentException ex) {
            return BadRequest(ex.Message);
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
        
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEstudio(int id, EstudioDTO updateEstudio) {
        try {
            var existingEstudio = await _estudioService.GetByIdAsync(id);
            if(existingEstudio == null) {
                return NotFound();
            }

            existingEstudio.Nombre = updateEstudio.Nombre;
            existingEstudio.Pais = updateEstudio.Pais;
            existingEstudio.Independiente = updateEstudio.Independiente;

            await _estudioService.UpdateAsync(existingEstudio);

            return NoContent();
        } catch (ArgumentException ex) {
            return BadRequest(ex.Message);
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEstudio(int id) {
        try {
            var estudio = await _estudioService.GetByIdAsync(id);
            if(estudio == null) {
                return NotFound();
            }

            await _estudioService.DeleteAsync(id);
            return NoContent();
        } catch (ArgumentException ex) {
            return BadRequest(ex.Message);
        } catch (Exception ex) {
            return StatusCode(500, ex.Message);
        }
        
    }
}