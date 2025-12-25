using ExtraApi.Domain.Enums;

namespace ExtraApi.Validators.ResponseModels.Posts
{
    public class PostResponseModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string? Excerpt { get; set; }
        public PostStatus PostStatus { get; set; }
        public DataStatus Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
