using AutoMapper;
using ExtraApi.Application.Mediator.Commands.PostCategoryCommands;
using ExtraApi.Application.Mediator.Results.PostCategoryResults.CommandResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Modify.PostCategoryHandlers
{
    public class UpdatePostCategoryCommandHandler : IRequestHandler<UpdatePostCategoryCommand, GetPostCategoryByIdCommandResult>
    {
        private readonly IPostCategoryRepository _repository;
        private readonly IMapper _mapper;

        public UpdatePostCategoryCommandHandler(IPostCategoryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetPostCategoryByIdCommandResult> Handle(UpdatePostCategoryCommand request, CancellationToken cancellationToken)
        {
            PostCategory postCategory = await _repository.GetByIdAsync(request.Id);

            if (postCategory == null)
                return null;

            _mapper.Map(request, postCategory);

            postCategory.UpdatedDate = DateTime.Now;
            postCategory.Status = Domain.Enums.DataStatus.Updated;
            await _repository.SaveChangesAsync();

            return _mapper.Map<GetPostCategoryByIdCommandResult>(postCategory);
        }
    }
}
