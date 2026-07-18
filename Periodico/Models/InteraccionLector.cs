using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Periodico.Models
{
    public class InteraccionLector
    {
        [Key]
        public int Id { get; set; }
        public int? id_noticia { get; set; }
        [ForeignKey(nameof(id_noticia))]
        public Noticia? Noticia { get; set; }
        public int? id_usuario { get; set; }
        [ForeignKey(nameof(id_usuario))]
        public Usuario? Usuario { get; set; }

        [Required(ErrorMessage = "El TiempoLecturaSegundos es requerido")]
        [StringLength(20, MinimumLength = 5)]
        public int? TiempoLecturaSegundos { get; set; }
        public bool? UsoResumen { get; set; }
        public bool? UsoAudio { get; set; }
        public DateTime? FechaInteraccion { get; set; }
    }
}
