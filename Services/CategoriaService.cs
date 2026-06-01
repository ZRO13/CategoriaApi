using CategoriaApi.Models;
using CategoriaApi.Services;
using CategoriaApi.Models;

namespace CategoriaApi.Services
{
    public class CategoriaService : ICategoriaService
    {
        private static List<Categoria> _categorias = new List<Categoria>
        {
            new Categoria
            {
                Id = 1,
                Codigo = "01",
                Nombre = "Tecnología",
                Descripcion = "Productos tecnológicos"
            },
            new Categoria
            {
                Id = 2,
                Codigo = "02",
                Nombre = "Ropa",
                Descripcion = "Prendas de vestir"
            },  
            new Categoria
            {
                Id = 3,
                Codigo = "03",
                Nombre = "Comestibles",
                Descripcion = "Alimentos"
            }
        };

        public List<Categoria> ObtenerTodas()
        {
            return _categorias;
        }

        public Categoria ObtenerPorId(int id)
        {
            return _categorias.FirstOrDefault(c => c.Id == id);
        }

        public Categoria Crear(Categoria categoria)
        {
            categoria.Id = _categorias.Max(c => c.Id) + 1;

            _categorias.Add(categoria);

            return categoria;
        }

        public bool Actualizar(int id, Categoria categoria)
        {
            var categoriaExistente = _categorias.FirstOrDefault(c => c.Id == id);

            if (categoriaExistente == null)
                return false;

            categoriaExistente.Codigo = categoria.Codigo;
            categoriaExistente.Nombre = categoria.Nombre;
            categoriaExistente.Descripcion = categoria.Descripcion;

            return true;
        }

        public bool Eliminar(int id)
        {
            var categoria = _categorias.FirstOrDefault(c => c.Id == id);

            if (categoria == null)
                return false;

            _categorias.Remove(categoria);

            return true;
        }
    }
}