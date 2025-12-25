using ExtraApi.Application.Mediator.Results.PostResults.CommandResults;
using ExtraApi.Domain.Enums;
using MediatR;

namespace ExtraApi.Application.Mediator.Commands.PostCommands
{
    public class CreatePostCommands : IRequest<GetPostCommandResult>
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string Excerpt { get; set; }
        public PostStatus PostStatus { get; set; }
    }
}
