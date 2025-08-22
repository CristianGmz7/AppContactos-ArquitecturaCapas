using System.ComponentModel.DataAnnotations;

namespace ProjectAppContactos.Models.Dtos.Contacto
{
    public class CreateContactoDto
    {
        [Display(Name = "Nombre")]
        [MaxLength(100, ErrorMessage = "El {0} no puede tener mas de {1} caracteres")]
        [Required(ErrorMessage = "El {0} es obligatorio")]
        public string Nombre { get; set; }

        [Display(Name = "Telefono")]
        [MaxLength(8, ErrorMessage = "El {0} no puede tener mas de {1} caracteres")]
        [Required(ErrorMessage = "El {0} es obligatorio")]
        public string Telefono { get; set; }

        [Display(Name = "Fecha de nacimiento")]
        public DateTime? FechaNacimiento { get; set; }
    }
}
