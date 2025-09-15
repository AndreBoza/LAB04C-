using Lab04_Andreboza.Models;

namespace Lab04_Andreboza.Repositories
{
    public class CategoriaRepository : GenericRepository<Categoria>, ICategoriaRepository
    {
        public CategoriaRepository(TiendadbContext context) : base(context)
        {
        }
        
    }
}