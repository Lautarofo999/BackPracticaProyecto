using CEntidades;
using CLogica.Contracts;
using CLogica.Implementations;
using Microsoft.AspNetCore.Mvc;


namespace WebApplication15.Controllers
{
    [ApiController]
    [Route("api/notebook")]
    public class NotebookController : Controller
    {
        ILogicaNotebook _logicaNotebook;

        public NotebookController(ILogicaNotebook logicaNotebook)
        {
            _logicaNotebook = logicaNotebook;
        }

        [HttpGet("Lista")]
        public async Task<IActionResult> DevolverListaNotebooks1()
        {
            try
            {
                return Ok(await _logicaNotebook.DevolverListaNotebooks());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerNotePorId(int id)
        {
            try
            {
                var notebook = await _logicaNotebook.ObtenerNotebookPorId(id);

                if (notebook == null)
                {
                    return NotFound("Notebook no encontrada");
                }

                return Ok(notebook);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost(Name = "AltaNotebook")]
        public async Task<IActionResult> AltaNotebook1(Notebook note)
        {
            try
            {
                var notebookExistente = await _logicaNotebook.ObtenerNotebookPorId(note.Id);
                if (notebookExistente != null)
                {
                    BadRequest("Notebook existe");
                }

                Notebook notebook = new Notebook()
                {
                    NombreProducto = note.NombreProducto,
                    MarcaProducto = note.MarcaProducto,
                    Precio = note.Precio,
                    Almacenamiento = note.Almacenamiento,
                    IdiomaTeclado = note.IdiomaTeclado,
                    CmAlto = note.CmAlto,
                    CmAncho = note.CmAncho
                };

                _logicaNotebook.AltaNotebook(note);
                return Ok($"Se ha creado un {notebook.NombreProducto}, su precio es de: $ {notebook.Precio}");

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpDelete("{IdNote}")]
        public async Task<IActionResult> BajaNotebook1(int IdNote)
        {
            try
            {
                var notebookExiste = await _logicaNotebook.ObtenerNotebookPorId(IdNote);

                if (notebookExiste == null)
                {
                    BadRequest("Notebook no encontrada");
                }

                await _logicaNotebook.BajaNotebook(IdNote);
                return Ok();

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("Modificar/{id}")]
        public async Task<IActionResult> ModificarNotebook(int id, Notebook note)
        {
            try
            {
                var notebook = await _logicaNotebook.ObtenerNotebookPorId(id);

                if (notebook == null)
                {
                    BadRequest("No ese encontro la notebook");
                }

                notebook.NombreProducto = note.NombreProducto;
                notebook.MarcaProducto = note.MarcaProducto;
                notebook.Precio = note.Precio;
                notebook.Almacenamiento = note.Almacenamiento;
                notebook.IdiomaTeclado = note.IdiomaTeclado;
                notebook.CmAlto = note.CmAlto;
                notebook.CmAncho = note.CmAncho;

                await _logicaNotebook.ModificarNotebook(notebook);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
        }

    }
}
