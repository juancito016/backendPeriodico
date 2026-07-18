namespace Periodico.DTOs
{
    public class InteraccionLectorDto
    {
        public int id_noticia { get; set; }
        public int id_usuario { get; set; }
        public int TiempoLecturaSegundos { get; set; }
        public bool UsoResumen { get; set; }
        public bool UsoAudio { get; set; }
        public DateTime FechaInteraccion { get; set; }
    }
}
