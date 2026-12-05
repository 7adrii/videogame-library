using System.ComponentModel.DataAnnotations;

namespace DTOs;

public class EstudioDTO {
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(100)]
    public string Nombre {get; set;} = string.Empty;

    [Required(ErrorMessage = "El pais es obligatorio.")]
    [MaxLength(60)]
    public string Pais {get; set;} = string.Empty;

    public bool Independiente {get; set;}
}