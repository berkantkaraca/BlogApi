namespace ExtraApi.Application.Mediator.Results.CategoryResults.CommandResults
{
    public class GetCategoryByIdCommandResult
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
