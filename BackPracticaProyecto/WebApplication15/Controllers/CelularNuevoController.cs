using CEntidades;
using CLogica.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication15.Controllers
{
    [ApiController]
    [Route("api/celularnuevo")]
    public class CelularNuevoController : Controller
    {
        ILogicaCelularNuevo _logicaCelularNuevo;
    
        public CelularNuevoController(ILogicaCelularNuevo logicaCelularNuevo)
        {
            _logicaCelularNuevo = logicaCelularNuevo;
        }

        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> DevolverListaCelularesNuevos1()
        {
            try
            {
                return Ok(await _logicaCelularNuevo.DevolverListaCelularesNuevos());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerCelularPorId(int id)
        {
            try
            {
                // Busca el celular por su ID en la base de datos
                var celularNuevo = await _logicaCelularNuevo.ObtenerCelularNuevoPorId(id);

                if (celularNuevo == null)
                {
                    return NotFound("Celular no encontrado");
                }

                return Ok(celularNuevo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost(Name = "AltaCeluNuevo")]
        public async Task<IActionResult> AltaCeulularNuevo1(CelularNuevo celuNuevo)
        {
            try
            {
                var celularExistente = await _logicaCelularNuevo.ObtenerCelularNuevoPorId(celuNuevo.Id);
                if (celularExistente != null)
                {
                    BadRequest("Celular existe");
                }

                CelularNuevo celularNuevo = new CelularNuevo()
                {

                    MarcaProducto = celuNuevo.MarcaProducto,
                    NombreProducto = celuNuevo.NombreProducto,
                    Precio = celuNuevo.Precio,
                    Almacenamiento =celuNuevo.Almacenamiento,
                    Garantia = celuNuevo.Garantia

                };

                _logicaCelularNuevo.AltaCelularNuevo(celuNuevo);
                return Ok($"Se ha añadido un celular nuevo, nombre: {celuNuevo.MarcaProducto}, precio: {celuNuevo.Precio}");

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCeluNuevo(int id)
        {
            try
            {
                var celularNuevoExiste = await _logicaCelularNuevo.ObtenerCelularNuevoPorId(id);
                if (celularNuevoExiste == null)
                {
                    return NotFound();
                }
                else
                {
                    await _logicaCelularNuevo.BajaCelularNuevo(id);
                    return Ok();
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("Modificar/{id}")]
        public async Task<IActionResult> ModificarCeluNuevo(int id, CelularNuevo celu)
        {
            try
            {
                var celular = await _logicaCelularNuevo.ObtenerCelularNuevoPorId(id);

                if (celular == null)
                {
                    return BadRequest("No ese encontro el celular");
                }
                else
                {
                    celular.NombreProducto = celu.NombreProducto;
                    celular.MarcaProducto = celu.MarcaProducto;
                    celular.Precio = celu.Precio;
                    celular.Almacenamiento = celu.Almacenamiento;
                    celular.Garantia = celu.Garantia;

                    await _logicaCelularNuevo.ModificarCelularNuevo(celular);
                    return Ok();
                }

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
