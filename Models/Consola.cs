using System.ComponentModel.DataAnnotations;

namespace Models;

public class Consola {
    public int Id {get; set;}

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(50)]
    public string Nombre {get; set;}

    [Required(ErrorMessage = "El fabricante es obligatorio.")]
    [MaxLength(50)]
    public string Fabricante {get; set;}

        public ICollection<Videojuego> Videojuego {get; set;} = new List<Videojuego>();
}