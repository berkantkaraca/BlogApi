using AutoMapper;
using ExtraApi.Application.Mediator.Commands.CommentCommands;
using ExtraApi.Application.Mediator.Results.CommentResults.CommandResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Modify.CommentHandlers
{
    public class RemoveCommentCommandHandler : IRequestHandler<RemoveCommentCommand, GetCommentCommandResult>
    {
        private readonly ICommentRepository _repository;
        private readonly IMapper _mapper;

        public RemoveCommentCommandHandler(ICommentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetCommentCommandResult> Handle(RemoveCommentCommand request, CancellationToken cancellationToken)
        {
            Comment comment = await _repository.GetByIdAsync(request.Id);
            await _repository.SoftDeleteAsync(comment);

            return _mapper.Map<GetCommentCommandResult>(comment);
        }
    }
}
