using AutoMapper;
using ExtraApi.Application.Mediator.Commands.CategoryCommands;
using ExtraApi.Application.Mediator.Results.CategoryResults.CommandResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Modify.CategoryHandlers
{
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, GetCategoryCommandResult>
    {
        private readonly ICategoryRepository _repository;
        private readonly IMapper _mapper;

        public CreateCategoryCommandHandler(ICategoryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetCategoryCommandResult> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = _mapper.Map<Category>(request);
            await _repository.CreateAsync(category);

            return _mapper.Map<GetCategoryCommandResult>(category);
        }
    }
}
