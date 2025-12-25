using ExtraApi.Application.Mediator.Results.CategoryResults.CommandResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Commands.CategoryCommands
{
    public class RemoveCategoryCommand : IRequest<GetCategoryCommandResult>
    {
        public int Id { get; set; }

        public RemoveCategoryCommand(int id)
        {
            Id = id;
        }
    }
}
