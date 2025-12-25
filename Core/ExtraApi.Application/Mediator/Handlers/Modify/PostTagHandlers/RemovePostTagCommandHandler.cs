using AutoMapper;
using ExtraApi.Application.Mediator.Commands.PostTagCommands;
using ExtraApi.Application.Mediator.Results.PostTagResults.CommandResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Modify.PostTagHandlers
{
    public class RemovePostTagCommandHandler : IRequestHandler<RemovePostTagCommand, GetPostTagCommandResult>
    {
        private readonly IPostTagRepository _repository;
        private readonly IMapper _mapper;

        public RemovePostTagCommandHandler(IPostTagRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetPostTagCommandResult> Handle(RemovePostTagCommand request, CancellationToken cancellationToken)
        {
            PostTag postTag = await _repository.GetByIdAsync(request.Id);
            await _repository.SoftDeleteAsync(postTag);

            return _mapper.Map<GetPostTagCommandResult>(postTag);
        }
    }
}
