using CLogica.Contracts;
using CEntidades;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication15.Controllers
{

    [Route("api/pedidos")]
    [ApiController]
    public class PedidosController : ControllerBase
    {
        private readonly ILogicaPedido _logica;
        private readonly ILogicaProducto _logicaProducto;

        public PedidosController(ILogicaPedido logica, ILogicaProducto logicaProducto)
        {
            _logica = logica;
            _logicaProducto = logicaProducto;
        }

        [HttpGet("ListaPedidos")]
        public async Task<IActionResult> ListaPedidos()
        {
            var pedidos = await _logica.DevolverListaPedidos();
            return Ok(pedidos);
        }

        [HttpGet("ListaP")]
        public async Task<IActionResult> DevolverListaProductos()
        {
            var productos = await _logicaProducto.DevolverListaProductos();
            return Ok(productos);
        }

        [HttpPost("AgregarAlCarrito")]
        public async Task<IActionResult> AgregarAlCarrito(string usuario, int productoId)
        {
            try
            {
                await _logica.AgregarProductoACarrito(usuario, productoId);
                return Ok("Producto agregado al carrito.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("ObtenerCarrito")]
        public async Task<IActionResult> ObtenerCarrito(string usuario)
        {
            var productos = await _logica.ObtenerCarrito(usuario);
            return Ok(productos);
        }

        [HttpPost("ConfirmarPedido")]
        public async Task<IActionResult> ConfirmarPedido(string usuario)
        {
            var carrito = await _logica.ObtenerCarrito(usuario);

            if (carrito == null || !carrito.Any())
                return BadRequest("El carrito está vacío.");

            var pedido = new Pedido
            {
                FechaPedido = DateTime.Now,
                CantidadProductos = carrito.Count,
                Productos = carrito,
                Usuario = usuario 
            };

            await _logica.AltaPedido(pedido);
            await _logica.CancelarCarrito(usuario);

            return Ok("Pedido confirmado.");
        }

        [HttpPost("CancelarCarrito")]
        public async Task<IActionResult> CancelarCarrito(string usuario)
        {
            var carrito = await _logica.ObtenerCarrito(usuario);

            if (carrito == null || !carrito.Any())
                return BadRequest("El carrito está vacío.");

            await _logica.CancelarCarrito(usuario);
            return Ok("Carrito cancelado.");
        }
    }
}
    
