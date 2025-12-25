using ExtraApi.Application.Mediator.Results.CategoryResults.CommandResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Commands.CategoryCommands
{
    public class CreateCategoryCommand : IRequest<GetCategoryCommandResult>
    {
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
