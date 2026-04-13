using CLogica.Contracts;
using CEntidades;
using Microsoft.AspNetCore.Mvc;
using CLogica.Implementations;

namespace WebApplication15.Controllers
{
    [Route("api/productos")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly ILogicaProducto _logicaProducto;

        public ProductosController(ILogicaProducto logicaProducto)
        {
            _logicaProducto = logicaProducto;
        }

        [HttpGet("Lista")]
        public async Task<IActionResult> DevolverListaProductos()
        {
            var productos = await _logicaProducto.DevolverListaProductos();
            return Ok(productos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerProductoPorId(int id)
        {
            try
            {
                var producto = await _logicaProducto.ObtenerProductoPorId(id);

                if (producto == null)
                {
                    return NotFound("Producto no encontrado");
                }

                return Ok(producto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("ModificarStock")]
        public async Task<IActionResult> ModificarStock(int id, int stock)
        {
            try
            {
                
                var producto = await _logicaProducto.ObtenerProductoPorId(id);

                if (producto == null)
                {
                    BadRequest("No ese encontro la notebook");
                }

                producto.Stock = stock;
                
                await _logicaProducto.ModificarStock(id, stock);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
