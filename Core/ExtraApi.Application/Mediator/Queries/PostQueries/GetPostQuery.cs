using ExtraApi.Application.Mediator.Results.PostResults.QueryResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Queries.PostQueries
{
    public class GetPostQuery : IRequest<List<GetPostQueryResult>>
    {

    }
}
