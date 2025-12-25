using ExtraApi.Application.Mediator.Results.PostCategoryResults.CommandResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Commands.PostCategoryCommands
{
    public class UpdatePostCategoryCommand : IRequest<GetPostCategoryByIdCommandResult>
    {
        public int Id { get; set; }
        public int PostId { get; set; }
        public int CategoryId { get; set; }
    }
}
