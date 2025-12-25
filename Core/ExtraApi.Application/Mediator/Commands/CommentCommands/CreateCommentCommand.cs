using ExtraApi.Application.Mediator.Results.CommentResults.CommandResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Commands.CommentCommands
{
    public class CreateCommentCommand : IRequest<GetCommentCommandResult>
    {
        public int PostId { get; set; }
        public string AuthorName { get; set; }
        public string Text { get; set; }
    }
}
