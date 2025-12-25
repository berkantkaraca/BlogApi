using AutoMapper;
using ExtraApi.Application.Mediator.Queries.PostTagQueries;
using ExtraApi.Application.Mediator.Results.PostTagResults.QueryResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Read.PostTagHandlers
{
    public class GetPostTagByIdQueryHandler : IRequestHandler<GetPostTagByIdQuery, GetPostTagByIdQueryResult>
    {
        private readonly IPostTagRepository _repository;
        private readonly IMapper _mapper;

        public GetPostTagByIdQueryHandler(IPostTagRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetPostTagByIdQueryResult> Handle(GetPostTagByIdQuery request, CancellationToken cancellationToken)
        {
            PostTag postTag = await _repository.GetByIdAsync(request.Id);

            return _mapper.Map<GetPostTagByIdQueryResult>(postTag);
        }
    }
}
