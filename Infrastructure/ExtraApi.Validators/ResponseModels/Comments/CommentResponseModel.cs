using ExtraApi.Domain.Enums;

namespace ExtraApi.Validators.ResponseModels.Comments
{
    public class CommentResponseModel
    {
        public int Id { get; set; }
        public string AuthorName { get; set; }
        public string Text { get; set; }
        public CommentApproveStatus CommentApproveStatus { get; set; }
        public DataStatus Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
