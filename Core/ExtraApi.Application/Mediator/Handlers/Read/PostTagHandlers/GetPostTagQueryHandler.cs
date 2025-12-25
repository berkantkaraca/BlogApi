using AutoMapper;
using ExtraApi.Application.Mediator.Queries.PostTagQueries;
using ExtraApi.Application.Mediator.Results.PostTagResults.QueryResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Read.PostTagHandlers
{
    public class GetPostTagQueryHandler : IRequestHandler<GetPostTagQuery, List<GetPostTagQueryResult>>
    {
        private readonly IPostTagRepository _repository;
        private readonly IMapper _mapper;

        public GetPostTagQueryHandler(IPostTagRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<GetPostTagQueryResult>> Handle(GetPostTagQuery request, CancellationToken cancellationToken)
        {
            List<PostTag> postTags = await _repository.GetAllAsync();

            return _mapper.Map<List<GetPostTagQueryResult>>(postTags);
        }
    }
}
