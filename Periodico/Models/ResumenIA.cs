using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Periodico.Models
{
    public class ResumenIA
    {
        [Key]
        public int Id { get; set; }
        public int? id_noticia { get; set; }
        [ForeignKey(nameof(id_noticia))]
        public Noticia? Noticia { get; set; }
        public string? Contenido { get; set; }
        public DateTime? FechaGeneracion { get; set; }
    }
}
