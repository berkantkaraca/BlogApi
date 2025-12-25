using AutoMapper;
using ExtraApi.Application.Mediator.Queries.PostCategoryQueries;
using ExtraApi.Application.Mediator.Results.PostCategoryResults.QueryResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Read.PostCategoryHandlers
{
    public class GetPostCategoryQueryHandler : IRequestHandler<GetPostCategoryQuery, List<GetPostCategoryQueryResult>>
    {
        private readonly IPostCategoryRepository _repository;
        private readonly IMapper _mapper;

        public GetPostCategoryQueryHandler(IPostCategoryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<GetPostCategoryQueryResult>> Handle(GetPostCategoryQuery request, CancellationToken cancellationToken)
        {
            List<PostCategory> postCategories = await _repository.GetAllAsync();

            return _mapper.Map<List<GetPostCategoryQueryResult>>(postCategories);
        }
    }
}
