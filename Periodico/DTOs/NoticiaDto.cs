namespace Periodico.DTOs
{
    public class NoticiaDto
    {
        public int id_categoria { get; set; }
        public int id_usuario { get; set; }
        public string Titulo { get; set; }
        public string Imagen { get; set; }
        public string Descripcion { get; set; }
        public string Estado { get; set; }
        public DateTime FechaPublicacion { get; set; }
        public DateTime FechaActualizacion { get; set; }

    }
}
