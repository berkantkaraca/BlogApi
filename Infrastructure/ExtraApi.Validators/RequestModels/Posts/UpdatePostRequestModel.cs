using ExtraApi.Domain.Enums;

namespace ExtraApi.Validators.RequestModels.Posts
{
    public class UpdatePostRequestModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string? Excerpt { get; set; }
        public PostStatus PostStatus { get; set; }
    }
}
