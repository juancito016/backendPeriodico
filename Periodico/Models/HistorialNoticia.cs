using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Periodico.Models
{
    public class HistorialNoticia
    {
        [Key]
        public int Id { get; set; }
        public int? id_noticia { get; set; }
        [ForeignKey(nameof(id_noticia))]
        public Noticia? Noticia { get; set; }
        public int? id_usuario { get; set; }
        [ForeignKey(nameof(id_usuario))]
        public Usuario? Usuario { get; set; }
        [Required(ErrorMessage = "El Accion es requerido")]
        public string? Accion { get; set; }
        [Required(ErrorMessage = "El Descripcion es requerido")]
        public string? Descripcion { get; set; }
        public DateTime? Fecha { get; set; }
    }
}
