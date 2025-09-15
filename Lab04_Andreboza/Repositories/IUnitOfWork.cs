using System;
using Lab04_Andreboza.Models;

namespace Lab04_Andreboza.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        // Repositorios genéricos
        IGenericRepository<Cliente> Clientes { get; }
        IGenericRepository<Categoria> Categorias { get; }
        IGenericRepository<Producto> Productos { get; }
        IGenericRepository<Ordene> Ordenes { get; }
        IGenericRepository<Detallesorden> DetallesOrden { get; }
        IGenericRepository<Pago> Pagos { get; }

        // Guardar cambios en la base de datos
        int SaveChanges();
    }
}