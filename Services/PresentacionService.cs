using TIENDA.Models;

namespace TIENDA.Services
{
    public class PresentacionService : IPresentacionService
    {
        private static List<Presentacion> _presentaciones = new List<Presentacion>
        {
            new Presentacion
            {
                Id = 1,
                Nombre = "Bulto",
                Tipo = "Bulto",
                Color = "#ffc107", // Amarillo
                Fracciones = 1,
                TipoMedida = "Bultos",
                Activo = true
            },
            new Presentacion
            {
                Id = 2,
                Nombre = "Unidad",
                Tipo = "Unidad",
                Color = "#007bff", // Azul
                Fracciones = 1,
                TipoMedida = "Unidades",
                Activo = true
            }
        };

        private static int _nextId = 3;

        public async Task<List<Presentacion>> ObtenerTodasAsync()
        {
            await Task.Delay(1); // Simular operación asíncrona
            return _presentaciones.Where(p => p.Activo).ToList();
        }

        public async Task<Presentacion?> ObtenerPorIdAsync(int id)
        {
            await Task.Delay(1);
            return _presentaciones.FirstOrDefault(p => p.Id == id && p.Activo);
        }

        public async Task<Presentacion> CrearAsync(Presentacion presentacion)
        {
            await Task.Delay(1);
            presentacion.Id = _nextId++;
            presentacion.Activo = true;
            _presentaciones.Add(presentacion);
            return presentacion;
        }

        public async Task<Presentacion> ActualizarAsync(Presentacion presentacion)
        {
            await Task.Delay(1);
            var index = _presentaciones.FindIndex(p => p.Id == presentacion.Id);
            if (index != -1)
            {
                _presentaciones[index] = presentacion;
            }
            return presentacion;
        }

        public async Task EliminarAsync(int id)
        {
            await Task.Delay(1);
            var presentacion = _presentaciones.FirstOrDefault(p => p.Id == id);
            if (presentacion != null)
            {
                presentacion.Activo = false; // Soft delete
            }
        }

        public async Task<List<Presentacion>> ObtenerPorTipoAsync(string tipo)
        {
            await Task.Delay(1);
            return _presentaciones.Where(p => p.Tipo == tipo && p.Activo).ToList();
        }

        public async Task<Presentacion?> ObtenerBultoAsync()
        {
            await Task.Delay(1);
            return _presentaciones.FirstOrDefault(p => p.Tipo == "Bulto" && p.Activo);
        }

        public async Task<Presentacion?> ObtenerUnidadAsync()
        {
            await Task.Delay(1);
            return _presentaciones.FirstOrDefault(p => p.Tipo == "Unidad" && p.Activo);
        }
    }
}
