using TIENDA.Models;

namespace TIENDA.Services
{
    public interface IMarcaService
    {
        Task<List<Marca>> ObtenerTodosAsync();
        Task<Marca?> ObtenerPorIdAsync(int id);
        Task<Marca> CrearAsync(Marca marca);
        Task<Marca> ActualizarAsync(Marca marca);
        Task EliminarAsync(int id);
    }
}
