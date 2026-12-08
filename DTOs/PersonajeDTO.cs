using System.ComponentModel.DataAnnotations;
using Models;

namespace DTOs;

public class PersonajeDTO { 
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(100)]
    public string Nombre {get; set;} = string.Empty;

    public bool EsJugable {get; set;}

    [Range(1, 100)]
    public int NivelPoder {get; set;}

    [Required(ErrorMessage = "El videojuego es obligatorio.")]
    public int VideojuegoId {get; set;}
}