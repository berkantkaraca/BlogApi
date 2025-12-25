using AutoMapper;
using ExtraApi.Application.Mediator.Commands.CommentCommands;
using ExtraApi.Application.Mediator.Results.CommentResults.CommandResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Modify.CommentHandlers
{
    public class UpdateCommentCommandHandler : IRequestHandler<UpdateCommentCommand, GetCommentCommandResult>
    {
        private readonly ICommentRepository _repository;
        private readonly IMapper _mapper;

        public UpdateCommentCommandHandler(ICommentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetCommentCommandResult> Handle(UpdateCommentCommand request, CancellationToken cancellationToken)
        {
            Comment comment = await _repository.GetByIdAsync(request.Id);

            if (comment == null)
                return null;

            _mapper.Map(request, comment);

            comment.UpdatedDate = DateTime.Now;
            comment.Status = Domain.Enums.DataStatus.Updated;
            await _repository.SaveChangesAsync();

            return _mapper.Map<GetCommentCommandResult>(comment);
        }
    }
}
