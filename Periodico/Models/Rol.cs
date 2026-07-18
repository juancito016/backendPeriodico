using System.ComponentModel.DataAnnotations;

namespace Periodico.Models
{
    public class Rol
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "El Nombre es requerido")]
        [StringLength(100, MinimumLength = 10)]
        public string? Nombre { get; set; }
        [Required(ErrorMessage = "El Nombre es requerido")]
        [StringLength(100, MinimumLength = 10)]
        public string? Descripcion { get; set; }
        [Required(ErrorMessage = "El Estado es requerido")]
        [StringLength(8, MinimumLength = 6)] //Activo o Inactivo
        public string? Estado { get; set; }
    }
}
