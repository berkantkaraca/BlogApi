using AutoMapper;
using ExtraApi.Application.Mediator.Queries.PostCategoryQueries;
using ExtraApi.Application.Mediator.Results.PostCategoryResults.QueryResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Read.PostCategoryHandlers
{
    public class GetPostCategoryByIdQueryHandler : IRequestHandler<GetPostCategoryByIdQuery, GetPostCategoryByIdQueryResult>
    {
        private readonly IPostCategoryRepository _repository;
        private readonly IMapper _mapper;

        public GetPostCategoryByIdQueryHandler(IPostCategoryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetPostCategoryByIdQueryResult> Handle(GetPostCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            PostCategory postCategory = await _repository.GetByIdAsync(request.Id);

            return _mapper.Map<GetPostCategoryByIdQueryResult>(postCategory);
        }
    }
}
