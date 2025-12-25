using ExtraApi.Application.Mediator.Results.CategoryResults.QueryResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Queries.CategoryQueries
{
    public class GetCategoryQuery : IRequest<List<GetCategoryQueryResult>>
    {

    }
}
