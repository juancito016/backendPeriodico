using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Periodico.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }
        public int? id_rol { get; set; }
        [ForeignKey(nameof(id_rol))]
        public Rol? Roles { get; set; }

        [Required(ErrorMessage = "El Nombre es requerido")]
        public string? Nombre { get; set; }
        [Required(ErrorMessage = "El Apellidos es requerido")]
        public string? Apellidos { get; set; }
        [Required(ErrorMessage = "El Correo es requerido")]
        public string? Correo { get; set; }
        [Required(ErrorMessage = "El Password es requerido")]
        public string? Password { get; set; }
        [Required(ErrorMessage = "El Estado es requerido")]
        [StringLength(8, MinimumLength = 6)] //Activo o Inactivo
        public string? Estado { get; set; }
        public DateTime? FechaRegistro { get; set; }
    }
}
