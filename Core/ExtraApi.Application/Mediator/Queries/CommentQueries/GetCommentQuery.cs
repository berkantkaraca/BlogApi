using ExtraApi.Application.Mediator.Results.CommentResults.QueryResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Queries.CommentQueries
{
    public class GetCommentQuery : IRequest<List<GetCommentQueryResult>>
    {

    }
}
