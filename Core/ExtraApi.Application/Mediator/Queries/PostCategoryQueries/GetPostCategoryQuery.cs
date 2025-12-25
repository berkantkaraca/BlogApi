using ExtraApi.Application.Mediator.Results.PostCategoryResults.QueryResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Queries.PostCategoryQueries
{
    public class GetPostCategoryQuery : IRequest<List<GetPostCategoryQueryResult>>
    {

    }
}
