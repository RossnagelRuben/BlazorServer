using TIENDA.Models;

namespace TIENDA.Services
{
    public interface IProveedorService
    {
        Task<List<Proveedor>> ObtenerTodosAsync();
        Task<Proveedor?> ObtenerPorIdAsync(int id);
        Task<Proveedor> CrearAsync(Proveedor proveedor);
        Task<Proveedor> ActualizarAsync(Proveedor proveedor);
        Task EliminarAsync(int id);
    }
}
