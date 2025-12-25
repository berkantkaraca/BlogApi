using ExtraApi.Application.Mediator.Results.PostTagResults.CommandResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Commands.PostTagCommands
{
    public class RemovePostTagCommand : IRequest<GetPostTagCommandResult>
    {
        public int Id { get; set; }

        public RemovePostTagCommand(int id)
        {
            Id = id;
        }
    }
}
