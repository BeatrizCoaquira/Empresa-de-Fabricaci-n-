using S5Fabrica.Models;

namespace S5Fabrica.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Producto> Productos { get; }
        IGenericRepository<Proveedor> Proveedores { get; }
        IGenericRepository<Produccion> Producciones { get; }
        IGenericRepository<Inventario> Inventarios { get; }
        IGenericRepository<Movimientoinventario> MovimientosInventario { get; }
        IGenericRepository<Etapaproduccion> EtapasProduccion { get; }
        IGenericRepository<Produccionetapa> ProduccionEtapas { get; }
        IGenericRepository<Inspeccioncalidad> InspeccionesCalidad { get; }
        IGenericRepository<Productodefectuoso> ProductosDefectuosos { get; }
        IGenericRepository<Evaluacionproveedor> EvaluacionesProveedor { get; }
        IGenericRepository<Proveedorproducto> ProveedorProductos { get; }

        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
