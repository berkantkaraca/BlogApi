using ExtraApi.Application.Mediator.Results.TagResults.QueryResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Queries.TagQueries
{
    public class GetTagQuery : IRequest<List<GetTagQueryResult>>
    {

    }
}
