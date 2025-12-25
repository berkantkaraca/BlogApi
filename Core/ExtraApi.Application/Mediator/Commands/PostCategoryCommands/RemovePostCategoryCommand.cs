using ExtraApi.Application.Mediator.Results.PostCategoryResults.CommandResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Commands.PostCategoryCommands
{
    public class RemovePostCategoryCommand : IRequest<GetPostCategoryByIdCommandResult>
    {
        public int Id { get; set; }

        public RemovePostCategoryCommand(int id)
        {
            Id = id;
        }
    }
}
