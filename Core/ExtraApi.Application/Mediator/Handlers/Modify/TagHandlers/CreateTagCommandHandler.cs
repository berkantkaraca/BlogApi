using AutoMapper;
using ExtraApi.Application.Mediator.Commands.TagCommands;
using ExtraApi.Application.Mediator.Results.TagResults.CommandResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Modify.TagHandlers
{
    public class CreateTagCommandHandler : IRequestHandler<CreateTagCommand, GetTagCommandResult>
    {
        private readonly ITagRepository _repository;
        private readonly IMapper _mapper;

        public CreateTagCommandHandler(ITagRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetTagCommandResult> Handle(CreateTagCommand request, CancellationToken cancellationToken)
        {
            var tag = _mapper.Map<Tag>(request);
            await _repository.CreateAsync(tag);

            return _mapper.Map<GetTagCommandResult>(tag);
        }
    }
}
