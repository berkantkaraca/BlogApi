using ExtraApi.Application.Mediator.Results.CommentResults.CommandResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Commands.CommentCommands
{
    public class RemoveCommentCommand : IRequest<GetCommentCommandResult>
    {
        public int Id { get; set; }

        public RemoveCommentCommand(int id)
        {
            Id = id;
        }
    }
}
