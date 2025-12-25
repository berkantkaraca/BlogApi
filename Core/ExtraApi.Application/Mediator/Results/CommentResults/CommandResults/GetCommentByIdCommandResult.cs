namespace ExtraApi.Application.Mediator.Results.CommentResults.CommandResults
{
    public class GetCommentByIdCommandResult
    {
        public int Id { get; set; }
        public string AuthorName { get; set; }
        public string Text { get; set; }
    }
}
