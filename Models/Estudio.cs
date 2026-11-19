using System.ComponentModel.DataAnnotations;

namespace Models;

public class Estudio {
    public int Id {get; set;}

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(100)]
    public string Nombre {get; set;}

    [Required(ErrorMessage = "El pais es obligatorio.")]
    [MaxLength(60)]
    public string Pais {get; set;}

    public bool Independiente {get; set;}

    public ICollection<Videojuego> Videojuego {get; set;} = new List<Videojuego>();
}