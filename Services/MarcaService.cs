using TIENDA.Models;

namespace TIENDA.Services
{
    public class MarcaService : IMarcaService
    {
        private List<Marca> _marcas = new();
        private int _nextId = 1;

        public MarcaService()
        {
            // Datos de ejemplo para desarrollo
            _marcas.Add(new Marca
            {
                Id = _nextId++,
                Descripcion = "HP",
                Activo = true
            });

            _marcas.Add(new Marca
            {
                Id = _nextId++,
                Descripcion = "Logitech",
                Activo = true
            });

            _marcas.Add(new Marca
            {
                Id = _nextId++,
                Descripcion = "Samsung",
                Activo = true
            });
        }

        public async Task<List<Marca>> ObtenerTodosAsync()
        {
            await Task.Delay(100);
            return _marcas.Where(m => m.Activo).ToList();
        }

        public async Task<Marca?> ObtenerPorIdAsync(int id)
        {
            await Task.Delay(100);
            return _marcas.FirstOrDefault(m => m.Id == id && m.Activo);
        }

        public async Task<Marca> CrearAsync(Marca marca)
        {
            await Task.Delay(100);
            marca.Id = _nextId++;
            marca.Activo = true;
            _marcas.Add(marca);
            return marca;
        }

        public async Task<Marca> ActualizarAsync(Marca marca)
        {
            await Task.Delay(100);
            var index = _marcas.FindIndex(m => m.Id == marca.Id);
            if (index != -1)
            {
                _marcas[index] = marca;
            }
            return marca;
        }

        public async Task EliminarAsync(int id)
        {
            await Task.Delay(100);
            var marca = _marcas.FirstOrDefault(m => m.Id == id);
            if (marca != null)
            {
                marca.Activo = false;
            }
        }
    }
}
