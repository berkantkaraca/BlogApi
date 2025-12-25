using ExtraApi.Application.Mediator.Results.PostCategoryResults.QueryResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Queries.PostCategoryQueries
{
    public class GetPostCategoryByIdQuery : IRequest<GetPostCategoryByIdQueryResult>
    {
        public int Id { get; set; }

        public GetPostCategoryByIdQuery(int id)
        {
            Id = id;
        }
    }
}
