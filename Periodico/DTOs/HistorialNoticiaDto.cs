namespace Periodico.DTOs
{
    public class HistorialNoticiaDto
    {
        public int id_noticia { get; set; }
        public int id_usuario { get; set; }
        public string Accion { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }

    }
}
