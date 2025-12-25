using ExtraApi.Application.Mediator.Results.CommentResults.QueryResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Queries.CommentQueries
{
    public class GetCommentByIdQuery : IRequest<GetCommentByIdQueryResult>
    {
        public int Id { get; set; }

        public GetCommentByIdQuery(int id)
        {
            Id = id;
        }
    }
}
