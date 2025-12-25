using AutoMapper;
using ExtraApi.Application.Mediator.Commands.PostCategoryCommands;
using ExtraApi.Application.Mediator.Results.PostCategoryResults.CommandResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Modify.PostCategoryHandlers
{
    public class RemovePostCategoryCommandHandler : IRequestHandler<RemovePostCategoryCommand, GetPostCategoryByIdCommandResult>
    {
        private readonly IPostCategoryRepository _repository;
        private readonly IMapper _mapper;

        public RemovePostCategoryCommandHandler(IPostCategoryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetPostCategoryByIdCommandResult> Handle(RemovePostCategoryCommand request, CancellationToken cancellationToken)
        {
            PostCategory postCategory = await _repository.GetByIdAsync(request.Id);
            await _repository.SoftDeleteAsync(postCategory);

            return _mapper.Map<GetPostCategoryByIdCommandResult>(postCategory);
        }
    }
}
