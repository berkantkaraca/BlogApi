using AutoMapper;
using ExtraApi.Application.Mediator.Queries.PostQueries;
using ExtraApi.Application.Mediator.Results.PostResults.QueryResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Read.PostHandlers
{
    public class GetPostByIdQueryHandler : IRequestHandler<GetPostByIdQuery, GetPostByIdQueryResult>
    {
        private readonly IPostRepository _repository;
        private readonly IMapper _mapper;

        public GetPostByIdQueryHandler(IPostRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetPostByIdQueryResult> Handle(GetPostByIdQuery request, CancellationToken cancellationToken)
        {
            Post post = await _repository.GetByIdAsync(request.Id);

            return _mapper.Map<GetPostByIdQueryResult>(post);
        }
    }
}
