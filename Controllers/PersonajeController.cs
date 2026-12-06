using DTOs;
using Microsoft.AspNetCore.Mvc;
using Models;
using Service;

namespace Controllers;

[Route("api/[controller]")]
[ApiController]
public class PersonajeController : ControllerBase {
    private readonly IPersonajeService _personajeService;

    public PersonajeController(IPersonajeService personajeService) {
        _personajeService = personajeService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Personaje>>> GetPersonajes() {
        return Ok(await _personajeService.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Personaje>> GetPersonaje(int id) {
        var personaje = await _personajeService.GetByIdAsync(id);
        if(personaje == null) {
            return NotFound();
        }

        return Ok(personaje);
    }

    [HttpPost]
    public async Task<ActionResult<Personaje>> CreatePersonaje(PersonajeDTO personajeDto) {
        var personaje = new Personaje {
            Nombre = personajeDto.Nombre,
            EsJugable = personajeDto.EsJugable,
            NivelPoder = personajeDto.NivelPoder,
            VideojuegoId = personajeDto.VideojuegoId
        };

        await _personajeService.AddAsync(personaje);
        return CreatedAtAction(nameof(GetPersonaje), new { id = personaje.Id }, personaje);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePersonaje(int id, PersonajeDTO updatePersonaje) {
        var existingPersonaje = await _personajeService.GetByIdAsync(id);
        if (existingPersonaje == null) {
            return NotFound();
        }

        existingPersonaje.Nombre = updatePersonaje.Nombre;
        existingPersonaje.EsJugable = updatePersonaje.EsJugable;
        existingPersonaje.NivelPoder = updatePersonaje.NivelPoder;
        existingPersonaje.VideojuegoId = updatePersonaje.VideojuegoId;

        await _personajeService.UpdateAsync(existingPersonaje);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePersonaje(int id) {
        var personaje = await _personajeService.GetByIdAsync(id);
        if(personaje == null) {
            return NotFound();
        }

        await _personajeService.DeleteAsync(id);
        return NoContent();
    }
}