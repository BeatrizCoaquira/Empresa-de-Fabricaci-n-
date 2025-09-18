using Microsoft.EntityFrameworkCore.Storage;
using S5Fabrica.Data;
using S5Fabrica.Models;
using S5Fabrica.Repositories.Interfaces;

namespace S5Fabrica.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly FabricaDbContext _context;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(FabricaDbContext context)
        {
            _context = context;
            Productos = new GenericRepository<Producto>(_context);
            Proveedores = new GenericRepository<Proveedor>(_context);
            Producciones = new GenericRepository<Produccion>(_context);
            Inventarios = new GenericRepository<Inventario>(_context);
            MovimientosInventario = new GenericRepository<Movimientoinventario>(_context);
            EtapasProduccion = new GenericRepository<Etapaproduccion>(_context);
            ProduccionEtapas = new GenericRepository<Produccionetapa>(_context);
            InspeccionesCalidad = new GenericRepository<Inspeccioncalidad>(_context);
            ProductosDefectuosos = new GenericRepository<Productodefectuoso>(_context);
            EvaluacionesProveedor = new GenericRepository<Evaluacionproveedor>(_context);
            ProveedorProductos = new GenericRepository<Proveedorproducto>(_context);
        }

        public IGenericRepository<Producto> Productos { get; }
        public IGenericRepository<Proveedor> Proveedores { get; }
        public IGenericRepository<Produccion> Producciones { get; }
        public IGenericRepository<Inventario> Inventarios { get; }
        public IGenericRepository<Movimientoinventario> MovimientosInventario { get; }
        public IGenericRepository<Etapaproduccion> EtapasProduccion { get; }
        public IGenericRepository<Produccionetapa> ProduccionEtapas { get; }
        public IGenericRepository<Inspeccioncalidad> InspeccionesCalidad { get; }
        public IGenericRepository<Productodefectuoso> ProductosDefectuosos { get; }
        public IGenericRepository<Evaluacionproveedor> EvaluacionesProveedor { get; }
        public IGenericRepository<Proveedorproducto> ProveedorProductos { get; }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}
