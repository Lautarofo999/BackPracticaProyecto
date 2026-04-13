using CEntidades;
using CLogica.Contracts;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace WebApplication15.Controllers
{
    [ApiController]
    [Route("api/cliente")]
    public class ClienteController : Controller
    {
        private readonly ILogicaCliente _logicaCliente;

        public ClienteController(ILogicaCliente logicaCliente)
        {
            _logicaCliente = logicaCliente;
        }

        [HttpGet("Lista")]
        public async Task<IActionResult> DevolverListaClientes()
        {
            try
            {
                var clientes = await _logicaCliente.DevolverListaClientes();
                return Ok(clientes);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Registrar")]
        public async Task<IActionResult> RegistrarCliente([FromBody] Cliente cliente)
        {
            try
            {
                var existeCliente = await _logicaCliente.NombreYaExistente(cliente.Usuario);
                if (existeCliente)
                {
                    throw new Exception("El nombre de usuario ya existe.");
                }

                await _logicaCliente.RegistrarCliente(cliente);

                return CreatedAtAction(nameof(RegistrarCliente), new { id = cliente.IdCliente }, cliente);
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
                bool esValido = _logicaCliente.InicioSesionValido(model.Usuario, model.Contrasenia);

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