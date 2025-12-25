using ExtraApi.Persistence.ContextClasses;
using ExtraApi.Domain.Entities;
using ExtraApi.Contract.RepositoryInterfaces;

namespace ExtraApi.Persistence.RepositoryConcretes
{
    public class CategoryRepository(MyContext context) : BaseRepository<Category>(context), ICategoryRepository
    {

    }
}
