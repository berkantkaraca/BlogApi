using AutoMapper;
using ExtraApi.Application.Mediator.Commands.PostTagCommands;
using ExtraApi.Application.Mediator.Results.PostTagResults.CommandResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Modify.PostTagHandlers
{
    public class CreatePostTagCommandHandler : IRequestHandler<CreatePostTagCommand, GetPostTagCommandResult>
    {
        private readonly IPostTagRepository _repository;
        private readonly IMapper _mapper;

        public CreatePostTagCommandHandler(IPostTagRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetPostTagCommandResult> Handle(CreatePostTagCommand request, CancellationToken cancellationToken)
        {
            var postTag = _mapper.Map<PostTag>(request);
            await _repository.CreateAsync(postTag);

            return _mapper.Map<GetPostTagCommandResult>(postTag);
        }
    }
}
