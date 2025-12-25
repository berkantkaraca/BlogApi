using ExtraApi.Domain.Enums;

namespace ExtraApi.Validators.RequestModels.Comments
{
    public class UpdateCommentRequestModel
    {
        public int Id { get; set; }
        public string AuthorName { get; set; }
        public string Text { get; set; }
        public CommentApproveStatus CommentApproveStatus { get; set; }
    }
}
