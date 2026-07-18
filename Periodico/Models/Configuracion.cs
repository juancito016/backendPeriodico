using System.ComponentModel.DataAnnotations;

namespace Periodico.Models
{
    public class Configuracion
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El Nombre es requerido")]
        public string? Nombre { get; set; }
        [Required(ErrorMessage = "El Descripcion es requerido")]
        public string? Descripcion { get; set; }
        [Required(ErrorMessage = "El Logo es requerido")]
        public string? Logo { get; set; }
        [Required(ErrorMessage = "El Correo es requerido")]
        public string? Correo { get; set; }
        [Required(ErrorMessage = "El Telefono es requerido")]
        public string? Telefono { get; set; }
        [Required(ErrorMessage = "El Direccion es requerido")]
        public string? Direccion { get; set; }
        public DateTime? FechaActualizacion { get; set; }
    }
}
