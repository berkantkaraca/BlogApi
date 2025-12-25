using AutoMapper;
using ExtraApi.Application.Mediator.Commands.CommentCommands;
using ExtraApi.Application.Mediator.Results.CommentResults.CommandResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Modify.CommentHandlers
{
    public class CreateCommentCommandHandler : IRequestHandler<CreateCommentCommand, GetCommentCommandResult>
    {
        private readonly ICommentRepository _repository;
        private readonly IMapper _mapper;

        public CreateCommentCommandHandler(ICommentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetCommentCommandResult> Handle(CreateCommentCommand request, CancellationToken cancellationToken)
        {
            var comment = _mapper.Map<Comment>(request);
            await _repository.CreateAsync(comment);

            return _mapper.Map<GetCommentCommandResult>(comment);
        }
    }
}
