namespace ExtraApi.Validators.RequestModels.PostTags
{
    public class UpdatePostTagRequestModel
    {
        public int Id { get; set; }
        public int PostId { get; set; }
        public int TagId { get; set; }
    }
}
