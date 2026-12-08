using System.ComponentModel.DataAnnotations;

namespace Models;

public class Personaje {
    public int Id {get; set;}

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(100)]
    public string Nombre {get; set;} = string.Empty;

    public bool EsJugable {get; set;}

    [Range(1, 100)]
    public int NivelPoder {get; set;}

    [Required(ErrorMessage = "El videojuego es obligatorio.")]
    public int VideojuegoId {get; set;}
    public Videojuego? Videojuego {get; set;}
}