using ExtraApi.Domain.Enums;

namespace ExtraApi.Application.Mediator.Results.PostResults.CommandResults
{
    public class GetPostByIdCommandResult
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Excerpt { get; set; }
        public PostStatus PostStatus { get; set; }

    }
}
