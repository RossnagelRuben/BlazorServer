using TIENDA.Models;

namespace TIENDA.Services
{
    public interface ITipoService
    {
        Task<List<Tipo>> ObtenerTodosAsync();
        Task<Tipo?> ObtenerPorIdAsync(int id);
        Task<Tipo> CrearAsync(Tipo tipo);
        Task<Tipo> ActualizarAsync(Tipo tipo);
        Task EliminarAsync(int id);
    }
}
