using System.ComponentModel.DataAnnotations;

namespace Models;

public class Videojuego {
    public int Id {get; set;}
    
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(150)]
    public string Nombre {get; set;}

    [Range(0, 100)]
    public int Metacritic {get; set;}

    [Range(0, 999.99)]
    public decimal PrecioSalida {get; set;}

    public bool TieneMultijugador {get; set;}

    public DateTime FechaLanzamiento {get; set;}

    [Required(ErrorMessage = "El estudio es obligatorio.")]
    public int EstudioId {get; set;}
    public Estudio? Estudio {get; set;}

    [Required(ErrorMessage = "El genero es obligatorio")]
    public int GeneroId {get; set;}
    public Genero? Genero {get; set;}

    public ICollection<Consola> Consola {get; set;} = new List<Consola>();
    public ICollection<Personaje> Personajes { get; set; } = new List<Personaje>();

}