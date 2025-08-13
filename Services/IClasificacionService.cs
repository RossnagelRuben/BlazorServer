using TIENDA.Models;

namespace TIENDA.Services
{
    public interface IClasificacionService
    {
        Task<List<Clasificacion>> ObtenerTodosAsync();
        Task<Clasificacion?> ObtenerPorIdAsync(int id);
        Task<Clasificacion> CrearAsync(Clasificacion clasificacion);
        Task<Clasificacion> ActualizarAsync(Clasificacion clasificacion);
        Task EliminarAsync(int id);
    }
}
