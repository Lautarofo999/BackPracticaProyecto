using CEntidades;
using CLogica.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication15.Controllers
{
    [ApiController]
    [Route("api/celularusado")]
    public class CelularUsadoController : Controller
    {
        ILogicaCelularUsado _logicaCelularUsado;

        public CelularUsadoController(ILogicaCelularUsado logicaCelularUsado)
        {
            _logicaCelularUsado = logicaCelularUsado;
        }


        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> DevolverListaCelularesUsados1()
        {
            try
            {
                return Ok(await _logicaCelularUsado.DevolverListaCelularesUsados());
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
                var celularUsado = await _logicaCelularUsado.ObtenerCelularUsadoPorId(id);

                if (celularUsado == null)
                {
                    return NotFound("Celular no encontrado");
                }

                return Ok(celularUsado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("AltaCelular")]
        public async Task<IActionResult> AltaCeulularUsado1(CelularUsado celuUsado)
        {
            try
            {
                var celularExistente = await _logicaCelularUsado.ObtenerCelularUsadoPorId(celuUsado.Id); 
                
                if (celularExistente != null)
                {
                    BadRequest("Celular existe");
                }

                CelularUsado celularUsado = new CelularUsado()
                {
                    MarcaProducto = celuUsado.MarcaProducto,
                    NombreProducto = celuUsado.NombreProducto,
                    Precio = celuUsado.Precio,
                    Almacenamiento = celuUsado.Almacenamiento,
                    Detalles = celuUsado.Detalles,
                    Uso = celuUsado.Uso,
                    CondicionBat = celuUsado.CondicionBat
                };

                _logicaCelularUsado.AltaCelularUsado(celuUsado);
                return Ok($"Se ha añadido un celular usado, nombre: {celuUsado.MarcaProducto}, precio: {celuUsado.Precio}");

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCeluUsado(int id)
        {
            try
            {
                var celularUsadoExiste = await _logicaCelularUsado.ObtenerCelularUsadoPorId(id);
                if (celularUsadoExiste == null)
                {
                    return NotFound();
                }
                else
                {
                    await _logicaCelularUsado.BajaCelularUsado(id);
                    return Ok();
                }
            }   
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("Modificar/{id}")]
        public async Task<IActionResult> ModificarCeluUsado(int id, CelularUsado celu)
        {
            try
            {
                var celular = await _logicaCelularUsado.ObtenerCelularUsadoPorId(id);

                if (celular == null)
                {
                    BadRequest("No ese encontro el celular");
                }

                celular.NombreProducto = celu.NombreProducto;
                celular.MarcaProducto = celu.MarcaProducto;
                celular.Precio = celu.Precio;
                celular.Almacenamiento = celu.Almacenamiento;
                celular.Detalles = celu.Detalles;
                celular.Uso = celu.Uso;
                celular.CondicionBat = celu.CondicionBat;

                await _logicaCelularUsado.ModificarCelularUsado(celular);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
