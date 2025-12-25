namespace ExtraApi.Validators.RequestModels.PostCategories
{
    public class UpdatePostCategoryRequestModel
    {
        public int Id { get; set; }
        public int PostId { get; set; }
        public int CategoryId { get; set; }
    }
}
