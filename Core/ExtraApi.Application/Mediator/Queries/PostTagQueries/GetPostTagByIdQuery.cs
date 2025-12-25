using ExtraApi.Application.Mediator.Results.PostTagResults.QueryResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Queries.PostTagQueries
{
    public class GetPostTagByIdQuery : IRequest<GetPostTagByIdQueryResult>
    {
        public int Id { get; set; }

        public GetPostTagByIdQuery(int id)
        {
            Id = id;
        }
    }
}
