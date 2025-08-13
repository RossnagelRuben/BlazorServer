using TIENDA.Models;

namespace TIENDA.Services
{
    public class ClasificacionService : IClasificacionService
    {
        private List<Clasificacion> _clasificaciones = new();
        private int _nextId = 1;

        public ClasificacionService()
        {
            // Datos de ejemplo para desarrollo
            _clasificaciones.Add(new Clasificacion
            {
                Id = _nextId++,
                Nombre = "Electrónicos",
                Descripcion = "Productos electrónicos y tecnológicos",
                Activo = true
            });

            _clasificaciones.Add(new Clasificacion
            {
                Id = _nextId++,
                Nombre = "Hogar",
                Descripcion = "Productos para el hogar",
                Activo = true
            });

            _clasificaciones.Add(new Clasificacion
            {
                Id = _nextId++,
                Nombre = "Oficina",
                Descripcion = "Productos de oficina",
                Activo = true
            });
        }

        public async Task<List<Clasificacion>> ObtenerTodosAsync()
        {
            await Task.Delay(100); // Simular operación asíncrona
            return _clasificaciones.Where(c => c.Activo).ToList();
        }

        public async Task<Clasificacion?> ObtenerPorIdAsync(int id)
        {
            await Task.Delay(100); // Simular operación asíncrona
            return _clasificaciones.FirstOrDefault(c => c.Id == id && c.Activo);
        }

        public async Task<Clasificacion> CrearAsync(Clasificacion clasificacion)
        {
            await Task.Delay(100); // Simular operación asíncrona
            clasificacion.Id = _nextId++;
            clasificacion.Activo = true;
            _clasificaciones.Add(clasificacion);
            return clasificacion;
        }

        public async Task<Clasificacion> ActualizarAsync(Clasificacion clasificacion)
        {
            await Task.Delay(100); // Simular operación asíncrona
            var index = _clasificaciones.FindIndex(c => c.Id == clasificacion.Id);
            if (index != -1)
            {
                _clasificaciones[index] = clasificacion;
            }
            return clasificacion;
        }

        public async Task EliminarAsync(int id)
        {
            await Task.Delay(100); // Simular operación asíncrona
            var clasificacion = _clasificaciones.FirstOrDefault(c => c.Id == id);
            if (clasificacion != null)
            {
                clasificacion.Activo = false; // Soft delete
            }
        }
    }
}
