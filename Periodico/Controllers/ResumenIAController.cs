using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Periodico.Data;
using Periodico.Models;
using Periodico.DTOs;

namespace Periodico.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResumenIAController : ControllerBase
    {
        private readonly DBconexion _context;

        public ResumenIAController(DBconexion context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResumenIA>>> GetResumenIAs()
        {
            return await _context.ResumenIAs.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResumenIA>> GetResumenIA(int id)
        {
            var resumenIA = await _context.ResumenIAs.FindAsync(id);
            if (resumenIA == null) return NotFound();
            return resumenIA;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutResumenIA(int id, ResumenIADto dto)
        {
            var resumenIA = await _context.ResumenIAs.FindAsync(id);
            if (resumenIA == null) return NotFound();

            resumenIA.id_noticia = dto.id_noticia;
            resumenIA.Contenido = dto.Contenido;
            resumenIA.FechaGeneracion = dto.FechaGeneracion;

            _context.Entry(resumenIA).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ResumenIAExists(id)) return NotFound();
                else throw;
            }
            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<ResumenIA>> PostResumenIA(ResumenIADto dto)
        {
            var resumenIA = new ResumenIA
            {
                id_noticia = dto.id_noticia,
                Contenido = dto.Contenido,
                FechaGeneracion = dto.FechaGeneracion
            };
            
            _context.ResumenIAs.Add(resumenIA);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction("GetResumenIA", new { id = resumenIA.Id }, resumenIA);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteResumenIA(int id)
        {
            var resumenIA = await _context.ResumenIAs.FindAsync(id);
            if (resumenIA == null) return NotFound();
            _context.ResumenIAs.Remove(resumenIA);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool ResumenIAExists(int id)
        {
            return _context.ResumenIAs.Any(e => e.Id == id);
        }
    }
}
