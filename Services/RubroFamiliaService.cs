using TIENDA.Models;

namespace TIENDA.Services
{
    public class RubroFamiliaService : IRubroFamiliaService
    {
        private List<RubroFamilia> _rubrosFamilias = new();
        private int _nextId = 1;

        public RubroFamiliaService()
        {
            // Datos de ejemplo para desarrollo
            _rubrosFamilias.Add(new RubroFamilia
            {
                Id = _nextId++,
                Nombre = "Computadoras",
                Descripcion = "Computadoras y laptops",
                Activo = true
            });

            _rubrosFamilias.Add(new RubroFamilia
            {
                Id = _nextId++,
                Nombre = "Periféricos",
                Descripcion = "Mouse, teclados, etc.",
                Activo = true
            });

            _rubrosFamilias.Add(new RubroFamilia
            {
                Id = _nextId++,
                Nombre = "Accesorios",
                Descripcion = "Accesorios varios",
                Activo = true
            });
        }

        public async Task<List<RubroFamilia>> ObtenerTodosAsync()
        {
            await Task.Delay(100);
            return _rubrosFamilias.Where(r => r.Activo).ToList();
        }

        public async Task<RubroFamilia?> ObtenerPorIdAsync(int id)
        {
            await Task.Delay(100);
            return _rubrosFamilias.FirstOrDefault(r => r.Id == id && r.Activo);
        }

        public async Task<RubroFamilia> CrearAsync(RubroFamilia rubroFamilia)
        {
            await Task.Delay(100);
            rubroFamilia.Id = _nextId++;
            rubroFamilia.Activo = true;
            _rubrosFamilias.Add(rubroFamilia);
            return rubroFamilia;
        }

        public async Task<RubroFamilia> ActualizarAsync(RubroFamilia rubroFamilia)
        {
            await Task.Delay(100);
            var index = _rubrosFamilias.FindIndex(r => r.Id == rubroFamilia.Id);
            if (index != -1)
            {
                _rubrosFamilias[index] = rubroFamilia;
            }
            return rubroFamilia;
        }

        public async Task EliminarAsync(int id)
        {
            await Task.Delay(100);
            var rubroFamilia = _rubrosFamilias.FirstOrDefault(r => r.Id == id);
            if (rubroFamilia != null)
            {
                rubroFamilia.Activo = false;
            }
        }
    }
}
