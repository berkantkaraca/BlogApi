namespace ExtraApi.Application.Mediator.Results.PostTagResults.CommandResults
{
    public class GetPostTagByIdCommandResult
    {
        public int Id { get; set; }
        public int PostId { get; set; }
        public int TagId { get; set; }
    }
}
