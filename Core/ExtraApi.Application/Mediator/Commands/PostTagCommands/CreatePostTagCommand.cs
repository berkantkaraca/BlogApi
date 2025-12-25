using ExtraApi.Application.Mediator.Results.PostTagResults.CommandResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Commands.PostTagCommands
{
    public class CreatePostTagCommand : IRequest<GetPostTagCommandResult>
    {
        public int PostId { get; set; }
        public int TagId { get; set; }
    }
}
