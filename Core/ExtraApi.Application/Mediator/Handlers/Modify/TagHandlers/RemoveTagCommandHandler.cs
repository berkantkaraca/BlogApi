using AutoMapper;
using ExtraApi.Application.Mediator.Commands.TagCommands;
using ExtraApi.Application.Mediator.Results.TagResults.CommandResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Modify.TagHandlers
{
    public class RemoveTagCommandHandler : IRequestHandler<RemoveTagCommand, GetTagCommandResult>
    {
        private readonly ITagRepository _repository;
        private readonly IMapper _mapper;

        public RemoveTagCommandHandler(ITagRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetTagCommandResult> Handle(RemoveTagCommand request, CancellationToken cancellationToken)
        {
            Tag tag = await _repository.GetByIdAsync(request.Id);
            await _repository.SoftDeleteAsync(tag);

            return _mapper.Map<GetTagCommandResult>(tag);
        }
    }
}
