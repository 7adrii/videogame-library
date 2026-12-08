using System.ComponentModel.DataAnnotations;

namespace DTOs;

public class ConsolaDTO {
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(50)]
    public string Nombre {get; set;} = string.Empty;

    [Required(ErrorMessage = "El fabricante es obligatorio.")]
    [MaxLength(50)]
    public string Fabricante {get; set;} = string.Empty;
}