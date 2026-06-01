using CategoriaApi.Models;
using CategoriaApi.Services;
using Microsoft.AspNetCore.Mvc;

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

        [HttpGet]
        public IActionResult ObtenerTodas()
        {
            return Ok(_categoriaService.ObtenerTodas());
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    mensaje = "El id debe ser mayor que cero"
                });
            }

            var categoria = _categoriaService.ObtenerPorId(id);

            if (categoria is null)
            {
                return NotFound(new
                {
                    mensaje = "Categoría no encontrada"
                });
            }

            return Ok(categoria);
        }

        [HttpPost]
        public IActionResult Crear([FromBody] Categoria categoria)
        {
            if (categoria is null)
            {
                return BadRequest(new
                {
                    mensaje = "La categoría es obligatoria"
                });
            }

            if (string.IsNullOrWhiteSpace(categoria.Nombre))
            {
                return BadRequest(new
                {
                    mensaje = "El nombre es obligatorio"
                });
            }

            var nuevaCategoria = _categoriaService.Crear(categoria);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = nuevaCategoria.Id },
                nuevaCategoria
            );
        }

        [HttpPut("{id}")]
        public IActionResult Actualizar(int id, [FromBody] Categoria categoria)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    mensaje = "El id debe ser mayor que cero"
                });
            }

            if (categoria is null)
            {
                return BadRequest(new
                {
                    mensaje = "La categoría es obligatoria"
                });
            }

            if (string.IsNullOrWhiteSpace(categoria.Nombre))
            {
                return BadRequest(new
                {
                    mensaje = "El nombre es obligatorio"
                });
            }

            var actualizado = _categoriaService.Actualizar(id, categoria);

            if (!actualizado)
            {
                return NotFound(new
                {
                    mensaje = "Categoría no encontrada"
                });
            }

            return Ok(new
            {
                mensaje = "Categoría actualizada correctamente"
            });
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    mensaje = "El id debe ser mayor que cero"
                });
            }

            var eliminado = _categoriaService.Eliminar(id);

            if (!eliminado)
            {
                return NotFound(new
                {
                    mensaje = "Categoría no encontrada"
                });
            }

            return Ok(new
            {
                mensaje = "Categoría eliminada correctamente"
            });
        }
    }
}