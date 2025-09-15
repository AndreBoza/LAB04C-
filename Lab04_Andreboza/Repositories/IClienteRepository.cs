using System.Collections.Generic;
using Lab04_Andreboza.Models;

namespace Lab04_Andreboza.Repositories
{
    public interface IClienteRepository
    {
        Cliente GetById(int id);
        IEnumerable<Cliente> GetAll();
        void Add(Cliente cliente);
        void Update(Cliente cliente);
        void Delete(int id);
    }
}