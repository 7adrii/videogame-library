using System.ComponentModel.DataAnnotations;

namespace Models;

public class Genero {
    public int Id {get; set;}

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(50)]
    public string Nombre {get; set;}

        public ICollection<Videojuego> Videojuego {get; set;} = new List<Videojuego>();
}