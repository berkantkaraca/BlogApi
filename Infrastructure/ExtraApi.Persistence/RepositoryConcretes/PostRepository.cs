using ExtraApi.Persistence.ContextClasses;
using ExtraApi.Domain.Entities;
using ExtraApi.Contract.RepositoryInterfaces;

namespace ExtraApi.Persistence.RepositoryConcretes
{
    public class PostRepository(MyContext context) : BaseRepository<Post>(context), IPostRepository
    {

    }
}
