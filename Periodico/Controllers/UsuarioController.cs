using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Periodico.Data;
using Periodico.DTOs;
using Periodico.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Periodico.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly DBconexion _context;
        private readonly IConfiguration _config;

        public UsuarioController(DBconexion context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // ==========================================
        // UTILIDADES: Hashing y Generación de Token
        // ==========================================
        private string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password)) return string.Empty;
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        private string GenerarToken(Usuario usuario)
        {
            var keyStr = _config["Jwt:Key"];
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyStr!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Email, usuario.Correo ?? ""),
                new Claim(ClaimTypes.Name, usuario.Nombre ?? "")
            };

            // Agregamos el rol al token para que [Authorize(Roles = "...")] funcione
            if (usuario.Roles != null && !string.IsNullOrEmpty(usuario.Roles.Nombre))
            {
                claims.Add(new Claim(ClaimTypes.Role, usuario.Roles.Nombre));
            }

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // ==========================================
        // HISTORIAS DE USUARIO
        // ==========================================

        // HU-01, HU-05: Login (Admin, Editor, Lector)
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UsuarioDto dto)
        {
            if (string.IsNullOrEmpty(dto.Correo) || string.IsNullOrEmpty(dto.Password))
                return BadRequest("Correo y Password son obligatorios.");

            var passHash = HashPassword(dto.Password);
            var usuario = await _context.Usuarios
                .Include(u => u.Roles)
                .FirstOrDefaultAsync(u => u.Correo == dto.Correo && u.Password == passHash);

            if (usuario == null)
                return Unauthorized("Credenciales incorrectas.");

            if (usuario.Estado == "Inactivo")
                return Unauthorized("La cuenta está desactivada.");

            var token = GenerarToken(usuario);
            return Ok(new { Token = token, Rol = usuario.Roles?.Nombre, Usuario = usuario.Nombre });
        }

        // HU-04: Registrar nuevo usuario visitante (por defecto Lector)
        [AllowAnonymous]
        [HttpPost("registro")]
        public async Task<IActionResult> Registro([FromBody] UsuarioDto dto)
        {
            var existe = await _context.Usuarios.AnyAsync(u => u.Correo == dto.Correo);
            if (existe) return BadRequest("El correo ya está registrado.");

            var rolLector = await _context.Roles.FirstOrDefaultAsync(r => r.Nombre == "Lector");
            if (rolLector == null)
            {
                rolLector = new Rol { Nombre = "Lector", Descripcion = "Usuario Lector del sistema", Estado = "Activo" };
                _context.Roles.Add(rolLector);
                await _context.SaveChangesAsync();
            }

            var usuario = new Usuario
            {
                id_rol = rolLector.Id,
                Nombre = dto.Nombre,
                Apellidos = dto.Apellidos,
                Correo = dto.Correo,
                Password = HashPassword(dto.Password),
                Estado = "Activo",
                FechaRegistro = DateTime.UtcNow
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return Ok("Usuario registrado exitosamente.");
        }

        // HU-02: Logout
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            return Ok(new { message = "Cierre de sesión exitoso. Por favor elimine el token en el cliente." });
        }

        // HU-03: Cambiar contraseña
        [Authorize]
        [HttpPut("cambiar-password")]
        public async Task<IActionResult> CambiarPassword([FromBody] Dictionary<string, string> datos)
        {
            if (!datos.ContainsKey("passwordActual") || !datos.ContainsKey("passwordNuevo"))
                return BadRequest("Se requiere 'passwordActual' y 'passwordNuevo'.");

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return Unauthorized();

            var usuario = await _context.Usuarios.FindAsync(int.Parse(userIdClaim));
            if (usuario == null) return NotFound();

            if (usuario.Password != HashPassword(datos["passwordActual"]))
                return BadRequest("La contraseña actual es incorrecta.");

            usuario.Password = HashPassword(datos["passwordNuevo"]);
            _context.Entry(usuario).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok("Contraseña actualizada exitosamente.");
        }

        // HU-06: Registrar Editor (Solo Admin)
        [Authorize(Roles = "Administrador")]
        [HttpPost("editor")]
        public async Task<IActionResult> RegistrarEditor([FromBody] UsuarioDto dto)
        {
            var existe = await _context.Usuarios.AnyAsync(u => u.Correo == dto.Correo);
            if (existe) return BadRequest("El correo ya está registrado.");

            var rolEditor = await _context.Roles.FirstOrDefaultAsync(r => r.Nombre == "Editor");
            if (rolEditor == null)
            {
                rolEditor = new Rol { Nombre = "Editor", Descripcion = "Usuario Editor del sistema", Estado = "Activo" };
                _context.Roles.Add(rolEditor);
                await _context.SaveChangesAsync();
            }

            var usuario = new Usuario
            {
                id_rol = rolEditor.Id,
                Nombre = dto.Nombre,
                Apellidos = dto.Apellidos,
                Correo = dto.Correo,
                Password = HashPassword(dto.Password),
                Estado = "Activo",
                FechaRegistro = DateTime.UtcNow
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return Ok("Editor registrado exitosamente.");
        }

        // HU-07: Ver listado de Editores (Solo Admin)
        [Authorize(Roles = "Administrador")]
        [HttpGet("editores")]
        public async Task<ActionResult<IEnumerable<UsuarioDto>>> GetEditores()
        {
            var editores = await _context.Usuarios
                .Include(u => u.Roles)
                .Where(u => u.Roles != null && u.Roles.Nombre == "Editor")
                .ToListAsync();

            return editores.Select(u => new UsuarioDto
            {
                id_rol = u.id_rol ?? 0,
                Nombre = u.Nombre,
                Apellidos = u.Apellidos,
                Correo = u.Correo,
                Password = "", // Ocultamos contraseña
                Estado = u.Estado,
                FechaRegistro = u.FechaRegistro ?? DateTime.MinValue
            }).ToList();
        }

        // HU-09: Desactivar editor (Solo Admin)
        [Authorize(Roles = "Administrador")]
        [HttpPut("desactivar-editor/{id}")]
        public async Task<IActionResult> DesactivarEditor(int id)
        {
            var usuario = await _context.Usuarios.Include(u => u.Roles).FirstOrDefaultAsync(u => u.Id == id);
            if (usuario == null) return NotFound();

            if (usuario.Roles?.Nombre != "Editor")
                return BadRequest("El usuario especificado no es un Editor.");

            usuario.Estado = "Inactivo";
            _context.Entry(usuario).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok("Editor desactivado exitosamente.");
        }

        // ==========================================
        // CRUD BÁSICO (HU-08 Incluido en el PutUsuario)
        // ==========================================

        [Authorize(Roles = "Administrador")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
        {
            return await _context.Usuarios.ToListAsync();
        }

        [Authorize(Roles = "Administrador")]
        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();
            return usuario;
        }

        // HU-08: Administrador edita los datos de un editor o cualquier usuario
        [Authorize(Roles = "Administrador")]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUsuario(int id, UsuarioDto dto)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();

            usuario.id_rol = dto.id_rol;
            usuario.Nombre = dto.Nombre;
            usuario.Apellidos = dto.Apellidos;
            usuario.Correo = dto.Correo;
            
            // Permitir que el admin cambie la contraseña si envía una nueva
            if (!string.IsNullOrEmpty(dto.Password))
            {
                usuario.Password = HashPassword(dto.Password);
            }
            
            usuario.Estado = dto.Estado;

            _context.Entry(usuario).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UsuarioExists(id)) return NotFound();
                else throw;
            }
            return NoContent();
        }

        [Authorize(Roles = "Administrador")]
        [HttpPost]
        public async Task<ActionResult<Usuario>> PostUsuario(UsuarioDto dto)
        {
            var usuario = new Usuario
            {
                id_rol = dto.id_rol,
                Nombre = dto.Nombre,
                Apellidos = dto.Apellidos,
                Correo = dto.Correo,
                Password = HashPassword(dto.Password),
                Estado = dto.Estado,
                FechaRegistro = dto.FechaRegistro
            };
            
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction("GetUsuario", new { id = usuario.Id }, usuario);
        }

        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();
            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.Id == id);
        }
    }
}
