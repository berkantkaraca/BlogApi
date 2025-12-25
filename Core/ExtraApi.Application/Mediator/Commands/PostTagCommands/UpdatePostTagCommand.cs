using ExtraApi.Application.Mediator.Results.PostTagResults.CommandResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Commands.PostTagCommands
{
    public class UpdatePostTagCommand : IRequest<GetPostTagCommandResult>
    {
        public int Id { get; set; }
        public int PostId { get; set; }
        public int TagId { get; set; }
    }
}
