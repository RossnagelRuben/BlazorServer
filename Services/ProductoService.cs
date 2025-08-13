using TIENDA.Models;

namespace TIENDA.Services
{
    public class ProductoService : IProductoService
    {
        private List<Producto> _productos = new();
        private int _nextId = 1;

        public ProductoService()
        {
            // Datos de ejemplo para desarrollo
            _productos.Add(new Producto
            {
                Id = _nextId++,
                DescripcionLarga = "Laptop HP Pavilion con procesador Intel i5",
                DescripcionCorta = "Laptop HP",
                CodigoFabrica = "HP-LAP-001",
                PrecioCompra = 25000.00m,
                PorcentajeCostos = 15.0m,
                CostoReal = 28750.00m,
                Observaciones = "Producto en buen estado",
                Impuestos = "21",
                PresentacionCompraId = 1,
                PresentacionVentaId = 1,
                ClasificacionId = 1,
                MarcaId = 1,
                RubroFamiliaId = 1,
                TipoId = 1,
                ControlaStock = true,
                Inhabilitado = false,
                FechaAlta = DateTime.Now.AddDays(-30),
                FechaUltimaModificacion = DateTime.Now
            });

            _productos.Add(new Producto
            {
                Id = _nextId++,
                DescripcionLarga = "Mouse inalámbrico Logitech con sensor óptico",
                DescripcionCorta = "Mouse Inalámbrico",
                CodigoFabrica = "LOG-MOU-002",
                PrecioCompra = 500.00m,
                PorcentajeCostos = 10.0m,
                CostoReal = 550.00m,
                Observaciones = "Nuevo en caja",
                Impuestos = "21",
                PresentacionCompraId = 2,
                PresentacionVentaId = 2,
                ClasificacionId = 1,
                MarcaId = 2,
                RubroFamiliaId = 2,
                TipoId = 1,
                ControlaStock = true,
                Inhabilitado = false,
                FechaAlta = DateTime.Now.AddDays(-15),
                FechaUltimaModificacion = DateTime.Now
            });
        }

        public async Task<List<Producto>> ObtenerTodosAsync()
        {
            await Task.Delay(100);
            return _productos.Where(p => !p.Inhabilitado).ToList();
        }

        public async Task<Producto?> ObtenerPorIdAsync(int id)
        {
            await Task.Delay(100);
            return _productos.FirstOrDefault(p => p.Id == id && !p.Inhabilitado);
        }

        public async Task<Producto> CrearAsync(Producto producto)
        {
            await Task.Delay(100);
            
            // Validaciones
            if (string.IsNullOrEmpty(producto.DescripcionLarga))
            {
                throw new ArgumentException("La descripción larga es obligatoria");
            }

            // Sincronizar descripción corta
            producto.DescripcionCorta = producto.DescripcionLarga.Length > 10 
                ? producto.DescripcionLarga.Substring(0, 10) 
                : producto.DescripcionLarga;

            // Calcular costo real
            producto.CostoReal = producto.PrecioCompra * (1 + producto.PorcentajeCostos / 100);

            // Configurar fechas
            producto.Id = _nextId++;
            producto.FechaAlta = DateTime.Now;
            producto.FechaUltimaModificacion = DateTime.Now;

            _productos.Add(producto);
            return producto;
        }

        public async Task<Producto> ActualizarAsync(Producto producto)
        {
            await Task.Delay(100);
            
            var productoExistente = _productos.FirstOrDefault(p => p.Id == producto.Id);
            if (productoExistente == null)
            {
                throw new ArgumentException("Producto no encontrado");
            }

            // Sincronizar descripción corta
            producto.DescripcionCorta = producto.DescripcionLarga.Length > 10 
                ? producto.DescripcionLarga.Substring(0, 10) 
                : producto.DescripcionLarga;

            // Calcular costo real
            producto.CostoReal = producto.PrecioCompra * (1 + producto.PorcentajeCostos / 100);

            // Mantener fecha de alta original
            producto.FechaAlta = productoExistente.FechaAlta;
            producto.FechaUltimaModificacion = DateTime.Now;

            var index = _productos.FindIndex(p => p.Id == producto.Id);
            if (index != -1)
            {
                _productos[index] = producto;
            }
            
            return producto;
        }

        public async Task EliminarAsync(int id)
        {
            await Task.Delay(100);
            var producto = _productos.FirstOrDefault(p => p.Id == id);
            if (producto != null)
            {
                producto.Inhabilitado = true; // Soft delete
            }
        }
    }
}
