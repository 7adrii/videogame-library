using System.ComponentModel.DataAnnotations;

namespace DTOs;

public class VideojuegoDTO {

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(150)]
    public string Nombre {get; set;} = string.Empty;

    [Range(0, 100)]
    public int Metacritic {get; set;}

    [Range(0, 999.99)]
    public decimal PrecioSalida {get; set;}

    public bool TieneMultijugador {get; set;}

    public DateTime FechaLanzamiento {get; set;}

    [Required(ErrorMessage = "El estudio es obligatorio.")]
    public int EstudioId {get; set;}

    [Required(ErrorMessage = "El genero es obligatorio.")]
    public int GeneroId {get; set;}

}