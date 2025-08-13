using TIENDA.Models;

namespace TIENDA.Services
{
    public class TipoService : ITipoService
    {
        private List<Tipo> _tipos = new();
        private int _nextId = 1;

        public TipoService()
        {
            // Datos de ejemplo para desarrollo
            _tipos.Add(new Tipo
            {
                Id = _nextId++,
                Nombre = "Hardware",
                Descripcion = "Componentes de hardware",
                Activo = true
            });

            _tipos.Add(new Tipo
            {
                Id = _nextId++,
                Nombre = "Software",
                Descripcion = "Software y licencias",
                Activo = true
            });

            _tipos.Add(new Tipo
            {
                Id = _nextId++,
                Nombre = "Consumibles",
                Descripcion = "Consumibles varios",
                Activo = true
            });
        }

        public async Task<List<Tipo>> ObtenerTodosAsync()
        {
            await Task.Delay(100);
            return _tipos.Where(t => t.Activo).ToList();
        }

        public async Task<Tipo?> ObtenerPorIdAsync(int id)
        {
            await Task.Delay(100);
            return _tipos.FirstOrDefault(t => t.Id == id && t.Activo);
        }

        public async Task<Tipo> CrearAsync(Tipo tipo)
        {
            await Task.Delay(100);
            tipo.Id = _nextId++;
            tipo.Activo = true;
            _tipos.Add(tipo);
            return tipo;
        }

        public async Task<Tipo> ActualizarAsync(Tipo tipo)
        {
            await Task.Delay(100);
            var index = _tipos.FindIndex(t => t.Id == tipo.Id);
            if (index != -1)
            {
                _tipos[index] = tipo;
            }
            return tipo;
        }

        public async Task EliminarAsync(int id)
        {
            await Task.Delay(100);
            var tipo = _tipos.FirstOrDefault(t => t.Id == id);
            if (tipo != null)
            {
                tipo.Activo = false;
            }
        }
    }
}
