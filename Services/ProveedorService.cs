using TIENDA.Models;

namespace TIENDA.Services
{
    public class ProveedorService : IProveedorService
    {
        private List<Proveedor> _proveedores = new();
        private int _nextId = 1;

        public ProveedorService()
        {
            // Datos de ejemplo para desarrollo
            _proveedores.Add(new Proveedor
            {
                Id = _nextId++,
                Nombre = "Distribuidora Central",
                Descripcion = "Proveedor principal de electrónicos",
                Codigo = "DC001",
                Activo = true
            });

            _proveedores.Add(new Proveedor
            {
                Id = _nextId++,
                Nombre = "TecnoSupply",
                Descripcion = "Proveedor de tecnología",
                Codigo = "TS002",
                Activo = true
            });

            _proveedores.Add(new Proveedor
            {
                Id = _nextId++,
                Nombre = "Accesorios Pro",
                Descripcion = "Proveedor de accesorios",
                Codigo = "AP003",
                Activo = true
            });
        }

        public async Task<List<Proveedor>> ObtenerTodosAsync()
        {
            await Task.Delay(100);
            return _proveedores.Where(p => p.Activo).ToList();
        }

        public async Task<Proveedor?> ObtenerPorIdAsync(int id)
        {
            await Task.Delay(100);
            return _proveedores.FirstOrDefault(p => p.Id == id && p.Activo);
        }

        public async Task<Proveedor> CrearAsync(Proveedor proveedor)
        {
            await Task.Delay(100);
            proveedor.Id = _nextId++;
            proveedor.Activo = true;
            _proveedores.Add(proveedor);
            return proveedor;
        }

        public async Task<Proveedor> ActualizarAsync(Proveedor proveedor)
        {
            await Task.Delay(100);
            var index = _proveedores.FindIndex(p => p.Id == proveedor.Id);
            if (index != -1)
            {
                _proveedores[index] = proveedor;
            }
            return proveedor;
        }

        public async Task EliminarAsync(int id)
        {
            await Task.Delay(100);
            var proveedor = _proveedores.FirstOrDefault(p => p.Id == id);
            if (proveedor != null)
            {
                proveedor.Activo = false;
            }
        }
    }
}
