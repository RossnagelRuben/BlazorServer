using TIENDA.Models;

namespace TIENDA.Services
{
    public interface IListaPrecioService
    {
        Task<List<ListaPrecio>> ObtenerTodosAsync();
        Task<ListaPrecio?> ObtenerPorIdAsync(int id);
        Task<ListaPrecio> CrearAsync(ListaPrecio listaPrecio);
        Task<ListaPrecio> ActualizarAsync(ListaPrecio listaPrecio);
        Task EliminarAsync(int id);
    }
}
