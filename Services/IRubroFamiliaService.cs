using TIENDA.Models;

namespace TIENDA.Services
{
    public interface IRubroFamiliaService
    {
        Task<List<RubroFamilia>> ObtenerTodosAsync();
        Task<RubroFamilia?> ObtenerPorIdAsync(int id);
        Task<RubroFamilia> CrearAsync(RubroFamilia rubroFamilia);
        Task<RubroFamilia> ActualizarAsync(RubroFamilia rubroFamilia);
        Task EliminarAsync(int id);
    }
}
