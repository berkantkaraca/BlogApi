namespace ExtraApi.Validators.RequestModels.Comments
{
    public class CreateCommentRequestModel
    {
        public int PostId { get; set; }
        public string AuthorName { get; set; }
        public string Text { get; set; }
    }
}
