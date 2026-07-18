using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Periodico.Data;
using Periodico.Models;
using Periodico.DTOs;

namespace Periodico.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HistorialNoticiaController : ControllerBase
    {
        private readonly DBconexion _context;

        public HistorialNoticiaController(DBconexion context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<HistorialNoticia>>> GetHistorialNoticias()
        {
            return await _context.HistorialNoticias.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HistorialNoticia>> GetHistorialNoticia(int id)
        {
            var historialNoticia = await _context.HistorialNoticias.FindAsync(id);
            if (historialNoticia == null) return NotFound();
            return historialNoticia;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutHistorialNoticia(int id, HistorialNoticiaDto dto)
        {
            var historialNoticia = await _context.HistorialNoticias.FindAsync(id);
            if (historialNoticia == null) return NotFound();

            historialNoticia.id_noticia = dto.id_noticia;
            historialNoticia.id_usuario = dto.id_usuario;
            historialNoticia.Accion = dto.Accion;
            historialNoticia.Descripcion = dto.Descripcion;
            historialNoticia.Fecha = dto.Fecha;

            _context.Entry(historialNoticia).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!HistorialNoticiaExists(id)) return NotFound();
                else throw;
            }
            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<HistorialNoticia>> PostHistorialNoticia(HistorialNoticiaDto dto)
        {
            var historialNoticia = new HistorialNoticia
            {
                id_noticia = dto.id_noticia,
                id_usuario = dto.id_usuario,
                Accion = dto.Accion,
                Descripcion = dto.Descripcion,
                Fecha = dto.Fecha
            };
            
            _context.HistorialNoticias.Add(historialNoticia);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction("GetHistorialNoticia", new { id = historialNoticia.Id }, historialNoticia);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHistorialNoticia(int id)
        {
            var historialNoticia = await _context.HistorialNoticias.FindAsync(id);
            if (historialNoticia == null) return NotFound();
            _context.HistorialNoticias.Remove(historialNoticia);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool HistorialNoticiaExists(int id)
        {
            return _context.HistorialNoticias.Any(e => e.Id == id);
        }
    }
}
