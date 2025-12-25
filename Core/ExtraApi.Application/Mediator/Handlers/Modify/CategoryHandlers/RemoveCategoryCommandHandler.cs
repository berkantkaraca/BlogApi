using AutoMapper;
using ExtraApi.Application.Mediator.Commands.CategoryCommands;
using ExtraApi.Application.Mediator.Results.CategoryResults.CommandResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Modify.CategoryHandlers
{
    public class RemoveCategoryCommandHandler : IRequestHandler<RemoveCategoryCommand, GetCategoryCommandResult>
    {
        private readonly ICategoryRepository _repository;
        private readonly IMapper _mapper;

        public RemoveCategoryCommandHandler(ICategoryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetCategoryCommandResult> Handle(RemoveCategoryCommand request, CancellationToken cancellationToken)
        {
            Category category = await _repository.GetByIdAsync(request.Id);
            await _repository.SoftDeleteAsync(category);

            return _mapper.Map<GetCategoryCommandResult>(category);
        }
    }
}
