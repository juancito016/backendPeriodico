namespace Periodico.DTOs
{
    public class UsuarioDto
    {
        public int id_rol { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Correo { get; set; }
        public string Password { get; set; }
        public string Estado { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}