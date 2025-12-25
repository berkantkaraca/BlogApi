using AutoMapper;
using ExtraApi.Application.Mediator.Queries.PostQueries;
using ExtraApi.Application.Mediator.Results.PostResults.QueryResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Read.PostHandlers
{
    public class GetPostQueryHandler : IRequestHandler<GetPostQuery, List<GetPostQueryResult>>
    {
        private readonly IPostRepository _repository;
        private readonly IMapper _mapper;

        public GetPostQueryHandler(IPostRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<GetPostQueryResult>> Handle(GetPostQuery request, CancellationToken cancellationToken)
        {
            List<Post> posts = await _repository.GetAllAsync();

            return _mapper.Map<List<GetPostQueryResult>>(posts);
        }
    }
}
