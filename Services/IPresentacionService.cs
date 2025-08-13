using TIENDA.Models;

namespace TIENDA.Services
{
    public interface IPresentacionService
    {
        Task<List<Presentacion>> ObtenerTodasAsync();
        Task<Presentacion?> ObtenerPorIdAsync(int id);
        Task<Presentacion> CrearAsync(Presentacion presentacion);
        Task<Presentacion> ActualizarAsync(Presentacion presentacion);
        Task EliminarAsync(int id);
        Task<List<Presentacion>> ObtenerPorTipoAsync(string tipo);
        Task<Presentacion?> ObtenerBultoAsync();
        Task<Presentacion?> ObtenerUnidadAsync();
    }
}
