using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Periodico.Data;
using Periodico.Models;
using Periodico.DTOs;

namespace Periodico.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfiguracionController : ControllerBase
    {
        private readonly DBconexion _context;

        public ConfiguracionController(DBconexion context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Configuracion>>> GetConfiguraciones()
        {
            return await _context.Configuraciones.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Configuracion>> GetConfiguracion(int id)
        {
            var configuracion = await _context.Configuraciones.FindAsync(id);
            if (configuracion == null) return NotFound();
            return configuracion;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutConfiguracion(int id, ConfiguracionDto dto)
        {
            var configuracion = await _context.Configuraciones.FindAsync(id);
            if (configuracion == null) return NotFound();

            configuracion.Nombre = dto.Nombre;
            configuracion.Descripcion = dto.Descripcion;
            configuracion.Logo = dto.Logo;
            configuracion.Correo = dto.Correo;
            configuracion.Telefono = dto.Telefono;
            configuracion.Direccion = dto.Direccion;
            configuracion.FechaActualizacion = dto.FechaActualizacion;

            _context.Entry(configuracion).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ConfiguracionExists(id)) return NotFound();
                else throw;
            }
            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Configuracion>> PostConfiguracion(ConfiguracionDto dto)
        {
            var configuracion = new Configuracion
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Logo = dto.Logo,
                Correo = dto.Correo,
                Telefono = dto.Telefono,
                Direccion = dto.Direccion,
                FechaActualizacion = dto.FechaActualizacion
            };
            
            _context.Configuraciones.Add(configuracion);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction("GetConfiguracion", new { id = configuracion.Id }, configuracion);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteConfiguracion(int id)
        {
            var configuracion = await _context.Configuraciones.FindAsync(id);
            if (configuracion == null) return NotFound();
            _context.Configuraciones.Remove(configuracion);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool ConfiguracionExists(int id)
        {
            return _context.Configuraciones.Any(e => e.Id == id);
        }
    }
}
