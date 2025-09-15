using Lab04_Andreboza.Models;

namespace Lab04_Andreboza.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TiendadbContext _context;

        // 🔹 Repositorios genéricos
        public IGenericRepository<Cliente> Clientes { get; }
        public IGenericRepository<Categoria> Categorias { get; }
        public IGenericRepository<Producto> Productos { get; }
        public IGenericRepository<Ordene> Ordenes { get; }
        public IGenericRepository<Detallesorden> DetallesOrden { get; }
        public IGenericRepository<Pago> Pagos { get; }

        public UnitOfWork(TiendadbContext context)
        {
            _context = context;

            // 🔹 Inicializamos repositorios genéricos
            Clientes = new GenericRepository<Cliente>(context);
            Categorias = new GenericRepository<Categoria>(context);
            Productos = new GenericRepository<Producto>(context);
            Ordenes = new GenericRepository<Ordene>(context);
            DetallesOrden = new GenericRepository<Detallesorden>(context);
            Pagos = new GenericRepository<Pago>(context);
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}