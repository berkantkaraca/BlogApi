using ExtraApi.Application.Mediator.Results.PostResults.QueryResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Queries.PostQueries
{
    public class GetPostByIdQuery : IRequest<GetPostByIdQueryResult>
    {
        public int Id { get; set; }

        public GetPostByIdQuery(int id)
        {
            Id = id;
        }
    }
}
