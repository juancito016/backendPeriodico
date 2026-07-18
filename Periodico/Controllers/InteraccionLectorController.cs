using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Periodico.Data;
using Periodico.Models;
using Periodico.DTOs;

namespace Periodico.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InteraccionLectorController : ControllerBase
    {
        private readonly DBconexion _context;

        public InteraccionLectorController(DBconexion context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InteraccionLector>>> GetInteraccionLectores()
        {
            return await _context.InteraccionLectores.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InteraccionLector>> GetInteraccionLector(int id)
        {
            var interaccionLector = await _context.InteraccionLectores.FindAsync(id);
            if (interaccionLector == null) return NotFound();
            return interaccionLector;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutInteraccionLector(int id, InteraccionLectorDto dto)
        {
            var interaccionLector = await _context.InteraccionLectores.FindAsync(id);
            if (interaccionLector == null) return NotFound();

            interaccionLector.id_noticia = dto.id_noticia;
            interaccionLector.id_usuario = dto.id_usuario;
            interaccionLector.TiempoLecturaSegundos = dto.TiempoLecturaSegundos;
            interaccionLector.UsoResumen = dto.UsoResumen;
            interaccionLector.UsoAudio = dto.UsoAudio;
            interaccionLector.FechaInteraccion = dto.FechaInteraccion;

            _context.Entry(interaccionLector).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InteraccionLectorExists(id)) return NotFound();
                else throw;
            }
            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<InteraccionLector>> PostInteraccionLector(InteraccionLectorDto dto)
        {
            var interaccionLector = new InteraccionLector
            {
                id_noticia = dto.id_noticia,
                id_usuario = dto.id_usuario,
                TiempoLecturaSegundos = dto.TiempoLecturaSegundos,
                UsoResumen = dto.UsoResumen,
                UsoAudio = dto.UsoAudio,
                FechaInteraccion = dto.FechaInteraccion
            };
            
            _context.InteraccionLectores.Add(interaccionLector);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction("GetInteraccionLector", new { id = interaccionLector.Id }, interaccionLector);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInteraccionLector(int id)
        {
            var interaccionLector = await _context.InteraccionLectores.FindAsync(id);
            if (interaccionLector == null) return NotFound();
            _context.InteraccionLectores.Remove(interaccionLector);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool InteraccionLectorExists(int id)
        {
            return _context.InteraccionLectores.Any(e => e.Id == id);
        }
    }
}
