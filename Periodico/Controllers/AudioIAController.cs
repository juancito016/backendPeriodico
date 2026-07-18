using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Periodico.Data;
using Periodico.Models;
using Periodico.DTOs;

namespace Periodico.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AudioIAController : ControllerBase
    {
        private readonly DBconexion _context;

        public AudioIAController(DBconexion context)
        {
            _context = context;
        }

        // GET: api/AudioIA
        // Devuelve el Modelo para que el cliente (frontend) pueda ver el "Id"
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AudioIA>>> GetAudioIAs()
        {
            return await _context.AudioIAs.ToListAsync();
        }

        // GET: api/AudioIA/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AudioIA>> GetAudioIA(int id)
        {
            var audioIA = await _context.AudioIAs.FindAsync(id);
            if (audioIA == null) return NotFound();
            return audioIA;
        }

        // PUT: api/AudioIA/5
        // Recibe el DTO para actualizar los datos sin exponer el ID interno
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAudioIA(int id, AudioIADto dto)
        {
            var audioIA = await _context.AudioIAs.FindAsync(id);
            if (audioIA == null) return NotFound();

            audioIA.id_noticia = dto.id_noticia;
            audioIA.AudioUrl = dto.AudioUrl;
            audioIA.Duracion = dto.Duracion;
            audioIA.FechaGeneracion = dto.FechaGeneracion;

            _context.Entry(audioIA).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AudioIAExists(id)) return NotFound();
                else throw;
            }
            return NoContent();
        }

        // POST: api/AudioIA
        // Recibe el DTO al momento de crear, ya que no se necesita el Id
        [HttpPost]
        public async Task<ActionResult<AudioIA>> PostAudioIA(AudioIADto dto)
        {
            var audioIA = new AudioIA
            {
                id_noticia = dto.id_noticia,
                AudioUrl = dto.AudioUrl,
                Duracion = dto.Duracion,
                FechaGeneracion = dto.FechaGeneracion
            };
            
            _context.AudioIAs.Add(audioIA);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction("GetAudioIA", new { id = audioIA.Id }, audioIA);
        }

        // DELETE: api/AudioIA/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAudioIA(int id)
        {
            var audioIA = await _context.AudioIAs.FindAsync(id);
            if (audioIA == null) return NotFound();
            _context.AudioIAs.Remove(audioIA);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool AudioIAExists(int id)
        {
            return _context.AudioIAs.Any(e => e.Id == id);
        }
    }
}
