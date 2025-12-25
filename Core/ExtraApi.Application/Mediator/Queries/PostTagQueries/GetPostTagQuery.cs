using ExtraApi.Application.Mediator.Results.PostTagResults.QueryResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Queries.PostTagQueries
{
    public class GetPostTagQuery : IRequest<List<GetPostTagQueryResult>>
    {

    }
}
