using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Periodico.Data;
using Periodico.Models;
using Periodico.DTOs;

namespace Periodico.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NoticiaController : ControllerBase
    {
        private readonly DBconexion _context;

        public NoticiaController(DBconexion context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Noticia>>> GetNoticias()
        {
            return await _context.Noticias.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Noticia>> GetNoticia(int id)
        {
            var noticia = await _context.Noticias.FindAsync(id);
            if (noticia == null) return NotFound();
            return noticia;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutNoticia(int id, NoticiaDto dto)
        {
            var noticia = await _context.Noticias.FindAsync(id);
            if (noticia == null) return NotFound();

            noticia.id_categoria = dto.id_categoria;
            noticia.id_usuario = dto.id_usuario;
            noticia.Titulo = dto.Titulo;
            noticia.Imagen = dto.Imagen;
            noticia.Descripcion = dto.Descripcion;
            noticia.Estado = dto.Estado;
            noticia.FechaPublicacion = dto.FechaPublicacion;
            noticia.FechaActualizacion = dto.FechaActualizacion;

            _context.Entry(noticia).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NoticiaExists(id)) return NotFound();
                else throw;
            }
            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Noticia>> PostNoticia(NoticiaDto dto)
        {
            var noticia = new Noticia
            {
                id_categoria = dto.id_categoria,
                id_usuario = dto.id_usuario,
                Titulo = dto.Titulo,
                Imagen = dto.Imagen,
                Descripcion = dto.Descripcion,
                Estado = dto.Estado,
                FechaPublicacion = dto.FechaPublicacion,
                FechaActualizacion = dto.FechaActualizacion
            };
            
            _context.Noticias.Add(noticia);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction("GetNoticia", new { id = noticia.Id }, noticia);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNoticia(int id)
        {
            var noticia = await _context.Noticias.FindAsync(id);
            if (noticia == null) return NotFound();
            _context.Noticias.Remove(noticia);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool NoticiaExists(int id)
        {
            return _context.Noticias.Any(e => e.Id == id);
        }
    }
}
