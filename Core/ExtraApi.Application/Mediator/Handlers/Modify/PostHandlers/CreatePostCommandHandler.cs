using AutoMapper;
using ExtraApi.Application.Mediator.Commands.PostCommands;
using ExtraApi.Application.Mediator.Results.PostResults.CommandResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Modify.PostHandlers
{
    public class CreatePostCommandHandler : IRequestHandler<CreatePostCommands, GetPostCommandResult>
    {
        private readonly IPostRepository _repository;
        private readonly IMapper _mapper;

        public CreatePostCommandHandler(IPostRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetPostCommandResult> Handle(CreatePostCommands request, CancellationToken cancellationToken)
        {
            var post = _mapper.Map<Post>(request);
            await _repository.CreateAsync(post);

            return _mapper.Map<GetPostCommandResult>(post);
        }
    }
}
