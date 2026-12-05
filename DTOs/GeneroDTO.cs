using System.ComponentModel.DataAnnotations;

namespace DTOs;

public class GeneroDTO {
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(50)]
    public string Nombre {get; set;} = string.Empty;
}