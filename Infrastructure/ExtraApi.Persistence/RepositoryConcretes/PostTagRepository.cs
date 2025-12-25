using ExtraApi.Persistence.ContextClasses;
using ExtraApi.Domain.Entities;
using ExtraApi.Contract.RepositoryInterfaces;

namespace ExtraApi.Persistence.RepositoryConcretes
{
    public class PostTagRepository(MyContext context) : BaseRepository<PostTag>(context), IPostTagRepository
    {

    }
}
