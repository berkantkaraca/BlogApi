using ExtraApi.Domain.Enums;

namespace ExtraApi.Domain.Entities
{
    /// <summary>
    /// Bir yazıya kullanıcı yorumu eklenebilir.
    /// </summary>
    public class Comment : BaseEntity
    {
        public string AuthorName { get; set; }
        public string Text { get; set; }
        public CommentApproveStatus CommentApproveStatus { get; set; }

    }
}
