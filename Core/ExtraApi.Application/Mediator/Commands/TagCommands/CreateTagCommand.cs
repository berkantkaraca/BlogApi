using ExtraApi.Application.Mediator.Results.TagResults.CommandResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Commands.TagCommands
{
    public class CreateTagCommand : IRequest<GetTagCommandResult>
    {
        public string Name { get; set; }
    }
}
