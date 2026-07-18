using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Periodico.Models
{
    public class Noticia
    {
        [Key]
        public int Id { get; set; }
        public int? id_categoria { get; set; }
        [ForeignKey(nameof(id_categoria))]
        public Categoria? Categoria { get; set; }

        public int? id_usuario { get; set; }
        [ForeignKey(nameof(id_usuario))]
        public Usuario? Usuario { get; set; }
        [Required(ErrorMessage = "El Titulo es requerido")]
        public string? Titulo { get; set; }
        [Required(ErrorMessage = "El Imagen es requerido")]
        public string? Imagen { get; set; }
        [Required(ErrorMessage = "El Descripcion es requerido")]
        public string? Descripcion { get; set; }
        [Required(ErrorMessage = "El Estado es requerido")]
        [StringLength(8, MinimumLength = 6)] //Activo o Inactivo
        public string? Estado { get; set; }
        public DateTime? FechaPublicacion { get; set; }
        public DateTime? FechaActualizacion { get; set; }
    }
}
