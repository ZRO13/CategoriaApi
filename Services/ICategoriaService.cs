
    using CategoriaApi.Models;

    namespace CategoriaApi.Services
    {
        public interface ICategoriaService
        {
            List<Categoria> ObtenerTodas();
            Categoria ObtenerPorId(int id);
            Categoria Crear(Categoria categoria);
            bool Actualizar(int id, Categoria categoria);
            bool Eliminar(int id);
        }
    }
