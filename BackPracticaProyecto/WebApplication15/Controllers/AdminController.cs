using CLogica.Contracts;
using Microsoft.AspNetCore.Mvc;
using CEntidades;

namespace WebApplication15.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : Controller
    {
        private readonly ILogicaAdministrador _logicaAdministrador;

        public AdminController(ILogicaAdministrador logicaAdministrador)
        {
            _logicaAdministrador = logicaAdministrador;
        }

        [HttpGet("Lista")]
        public async Task<IActionResult> DevolverListaAdministradores()
        {
            try
            {
                var administradores = await _logicaAdministrador.DevolverListaAdministradores();
                return Ok(administradores);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Registrar")]
        public async Task<IActionResult>RegistrarAdmin([FromBody] Administrador admin)
        {
            try
            {
                var existeAdmin = await _logicaAdministrador.NombreYaExistente(admin.Usuario);
                if (existeAdmin)
                {
                    throw new Exception("El nombre de usuario ya existe.");
                }

                await _logicaAdministrador.RegistrarAdministrador(admin);

                return CreatedAtAction(nameof(RegistrarAdmin), new { id = admin.Id }, admin);
            }
                
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost("InicioSesion")]
        public async Task<IActionResult> InicioSesion([FromBody] Models.LoginModel model)
        {
            try
            {
                bool esValido = _logicaAdministrador.InicioSesionValido(model.Usuario, model.Contrasenia);

                if (esValido)
                {
                    return Ok("Inicio de sesión exitoso.");
                }
                else
                {
                    return Unauthorized("Usuario o contraseña incorrectos.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
