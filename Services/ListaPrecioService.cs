using TIENDA.Models;

namespace TIENDA.Services
{
    public class ListaPrecioService : IListaPrecioService
    {
        private static List<ListaPrecio> _listasPrecio = new()
        {
            new ListaPrecio 
            { 
                Id = 1, 
                Nombre = "GENERAL", 
                Descripcion = "Lista de precios general", 
                PorcentajeUtilidad = 0,
                Activo = true,
                FechaAlta = DateTime.Now
            },
            new ListaPrecio 
            { 
                Id = 2, 
                Nombre = "MAYORISTA", 
                Descripcion = "Lista de precios para mayoristas", 
                PorcentajeUtilidad = 15,
                Activo = true,
                FechaAlta = DateTime.Now
            },
            new ListaPrecio 
            { 
                Id = 3, 
                Nombre = "MINORISTA", 
                Descripcion = "Lista de precios para minoristas", 
                PorcentajeUtilidad = 30,
                Activo = true,
                FechaAlta = DateTime.Now
            }
        };

        public async Task<List<ListaPrecio>> ObtenerTodosAsync()
        {
            await Task.Delay(100); // Simular operación asíncrona
            return _listasPrecio.Where(l => l.Activo).ToList();
        }

        public async Task<ListaPrecio?> ObtenerPorIdAsync(int id)
        {
            await Task.Delay(100);
            return _listasPrecio.FirstOrDefault(l => l.Id == id && l.Activo);
        }

        public async Task<ListaPrecio> CrearAsync(ListaPrecio listaPrecio)
        {
            await Task.Delay(100);
            listaPrecio.Id = _listasPrecio.Max(l => l.Id) + 1;
            listaPrecio.FechaAlta = DateTime.Now;
            listaPrecio.Activo = true;
            _listasPrecio.Add(listaPrecio);
            return listaPrecio;
        }

        public async Task<ListaPrecio> ActualizarAsync(ListaPrecio listaPrecio)
        {
            await Task.Delay(100);
            var index = _listasPrecio.FindIndex(l => l.Id == listaPrecio.Id);
            if (index != -1)
            {
                listaPrecio.FechaUltimaModificacion = DateTime.Now;
                _listasPrecio[index] = listaPrecio;
            }
            return listaPrecio;
        }

        public async Task EliminarAsync(int id)
        {
            await Task.Delay(100);
            var listaPrecio = _listasPrecio.FirstOrDefault(l => l.Id == id);
            if (listaPrecio != null)
            {
                listaPrecio.Activo = false;
            }
        }
    }
}
