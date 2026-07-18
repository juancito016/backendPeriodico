using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Periodico.Models
{
    public class AudioIA
    {
        [Key]
        public int Id { get; set; }
        public int? id_noticia { get; set; }
        [ForeignKey(nameof(id_noticia))]
        public Noticia? Noticia { get; set; }
        public string? AudioUrl { get; set; }
        public int? Duracion { get; set; }
        public DateTime? FechaGeneracion { get; set; }
    }
}
