using ExtraApi.Application.Mediator.Results.PostCategoryResults.CommandResults;
using MediatR;

namespace ExtraApi.Application.Mediator.Commands.PostCategoryCommands
{
    public class CreatePostCategoryCommand : IRequest<GetPostCategoryByIdCommandResult>
    {
        public int PostId { get; set; }
        public int CategoryId { get; set; }
    }
}
