using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Periodico.Data;
using Periodico.Models;
using Periodico.DTOs;

namespace Periodico.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolController : ControllerBase
    {
        private readonly DBconexion _context;

        public RolController(DBconexion context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Rol>>> GetRoles()
        {
            return await _context.Roles.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Rol>> GetRol(int id)
        {
            var rol = await _context.Roles.FindAsync(id);
            if (rol == null) return NotFound();
            return rol;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutRol(int id, RolDto dto)
        {
            var rol = await _context.Roles.FindAsync(id);
            if (rol == null) return NotFound();

            rol.Nombre = dto.Nombre;
            rol.Descripcion = dto.Descripcion;
            rol.Estado = dto.Estado;

            _context.Entry(rol).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RolExists(id)) return NotFound();
                else throw;
            }
            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Rol>> PostRol(RolDto dto)
        {
            var rol = new Rol
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Estado = dto.Estado
            };
            
            _context.Roles.Add(rol);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction("GetRol", new { id = rol.Id }, rol);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRol(int id)
        {
            var rol = await _context.Roles.FindAsync(id);
            if (rol == null) return NotFound();
            _context.Roles.Remove(rol);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool RolExists(int id)
        {
            return _context.Roles.Any(e => e.Id == id);
        }
    }
}
