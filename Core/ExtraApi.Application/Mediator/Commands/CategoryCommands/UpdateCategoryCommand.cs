using ExtraApi.Application.Mediator.Results.CategoryResults.CommandResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Commands.CategoryCommands
{
    public class UpdateCategoryCommand : IRequest<GetCategoryCommandResult>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
