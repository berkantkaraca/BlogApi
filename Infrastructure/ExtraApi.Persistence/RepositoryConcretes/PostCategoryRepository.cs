using ExtraApi.Persistence.ContextClasses;
using ExtraApi.Domain.Entities;
using ExtraApi.Contract.RepositoryInterfaces;

namespace ExtraApi.Persistence.RepositoryConcretes
{
    public class PostCategoryRepository(MyContext context) : BaseRepository<PostCategory>(context), IPostCategoryRepository
    {

    }
}
