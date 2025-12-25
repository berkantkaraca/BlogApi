using ExtraApi.Persistence.ContextClasses;
using ExtraApi.Domain.Entities;
using ExtraApi.Contract.RepositoryInterfaces;

namespace ExtraApi.Persistence.RepositoryConcretes
{
    public class CommentRepository(MyContext context) : BaseRepository<Comment>(context), ICommentRepository
    {

    }
}
