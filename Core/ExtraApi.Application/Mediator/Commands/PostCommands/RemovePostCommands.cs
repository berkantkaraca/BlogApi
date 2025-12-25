using ExtraApi.Application.Mediator.Results.PostResults.CommandResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Commands.PostCommands
{
    public class RemovePostCommands : IRequest<GetPostCommandResult>
    {
        public int Id { get; set; }

        public RemovePostCommands(int id)
        {
            Id = id;
        }
    }
}
