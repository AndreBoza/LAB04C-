using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Lab04_Andreboza.Models;

namespace Lab04_Andreboza.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly TiendadbContext _context;

        public ClienteRepository(TiendadbContext context)
        {
            _context = context;
        }

        public Cliente GetById(int id)
        {
            return _context.Clientes.Find(id);
        }

        public IEnumerable<Cliente> GetAll()
        {
            return _context.Clientes.ToList();
        }

        public void Add(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
        }

        public void Update(Cliente cliente)
        {
            // ✅ Marca la entidad como modificada
            _context.Entry(cliente).State = EntityState.Modified;
        }

        public void Delete(int id)
        {
            var cliente = _context.Clientes.Find(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
            }
        }
    }
}