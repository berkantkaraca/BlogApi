using AutoMapper;
using ExtraApi.Application.Mediator.Commands.PostCategoryCommands;
using ExtraApi.Application.Mediator.Results.PostCategoryResults.CommandResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Modify.PostCategoryHandlers
{
    public class CreatePostCategoryCommandHandler : IRequestHandler<CreatePostCategoryCommand, GetPostCategoryByIdCommandResult>
    {
        private readonly IPostCategoryRepository _repository;
        private readonly IMapper _mapper;

        public CreatePostCategoryCommandHandler(IPostCategoryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetPostCategoryByIdCommandResult> Handle(CreatePostCategoryCommand request, CancellationToken cancellationToken)
        {
            var postCategory = _mapper.Map<PostCategory>(request);
            await _repository.CreateAsync(postCategory);

            return _mapper.Map<GetPostCategoryByIdCommandResult>(postCategory);
        }
    }
}
