using ExtraApi.Application.Mediator.Results.CommentResults.CommandResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Commands.CommentCommands
{
    public class UpdateCommentCommand : IRequest<GetCommentCommandResult>
    {
        public int Id { get; set; }
        public string AuthorName { get; set; }
        public string Text { get; set; }

    }
}
