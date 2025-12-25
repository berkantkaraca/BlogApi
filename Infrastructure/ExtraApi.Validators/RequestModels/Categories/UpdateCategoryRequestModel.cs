namespace ExtraApi.Validators.RequestModels.Categories
{
    public class UpdateCategoryRequestModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
