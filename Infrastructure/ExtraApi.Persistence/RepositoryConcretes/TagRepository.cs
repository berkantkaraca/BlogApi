using ExtraApi.Persistence.ContextClasses;
using ExtraApi.Domain.Entities;
using ExtraApi.Contract.RepositoryInterfaces;

namespace ExtraApi.Persistence.RepositoryConcretes
{
    public class TagRepository(MyContext context) : BaseRepository<Tag>(context), ITagRepository
    {

    }
}
