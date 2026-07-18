using Microsoft.EntityFrameworkCore;
using Periodico.Models;

namespace Periodico.Data
{
    public class DBconexion : DbContext
    {
        public DBconexion(DbContextOptions<DBconexion> options) : base(options) { }
        public DbSet<AudioIA> AudioIAs { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Configuracion> Configuraciones { get; set; }
        public DbSet<HistorialNoticia> HistorialNoticias { get; set; }
        public DbSet<InteraccionLector> InteraccionLectores { get; set; }
        public DbSet<Noticia> Noticias { get; set; }
        public DbSet<ResumenIA> ResumenIAs { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
    }
}
