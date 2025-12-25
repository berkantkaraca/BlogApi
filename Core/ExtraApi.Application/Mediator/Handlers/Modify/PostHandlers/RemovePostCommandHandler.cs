using AutoMapper;
using ExtraApi.Application.Mediator.Commands.PostCommands;
using ExtraApi.Application.Mediator.Results.PostResults.CommandResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Modify.PostHandlers
{
    public class RemovePostCommandHandler : IRequestHandler<RemovePostCommands, GetPostCommandResult>
    {
        private readonly IPostRepository _repository;
        private readonly IMapper _mapper;

        public RemovePostCommandHandler(IPostRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetPostCommandResult> Handle(RemovePostCommands request, CancellationToken cancellationToken)
        {
            Post post = await _repository.GetByIdAsync(request.Id);
            await _repository.SoftDeleteAsync(post);

            return _mapper.Map<GetPostCommandResult>(post);
        }
    }
}
