// Controllers/CategoriasController.cs
using CategoriaApi.Models;
using CategoriaApi.Services;
using Microsoft.AspNetCore.Mvc;
using CategoriaApi.Models;
using CategoriaApi.Services;

namespace CategoriaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        // GET: api/categorias
        [HttpGet]
        public IActionResult ObtenerTodas()
        {
            var categorias = _categoriaService.ObtenerTodas();

            return Ok(categorias);
        }

        // GET: api/categorias/1
        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            var categoria = _categoriaService.ObtenerPorId(id);

            if (categoria == null)
                return NotFound();

            return Ok(categoria);
        }

        // POST: api/categorias
        [HttpPost]
        public IActionResult Crear([FromBody] Categoria categoria)
        {
            var nuevaCategoria = _categoriaService.Crear(categoria);

            return Ok(nuevaCategoria);
        }

        // PUT: api/categorias/1
        [HttpPut("{id}")]
        public IActionResult Actualizar(int id, [FromBody] Categoria categoria)
        {
            var actualizado = _categoriaService.Actualizar(id, categoria);

            if (!actualizado)
                return NotFound();

            return Ok(new
            {
                mensaje = "Categoría actualizada correctamente"
            });
        }

        // DELETE: api/categorias/1
        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            var eliminado = _categoriaService.Eliminar(id);

            if (!eliminado)
                return NotFound();

            return Ok(new
            {
                mensaje = "Categoría eliminada correctamente"
            });
        }
    }
}