using ExtraApi.Domain.Enums;

namespace ExtraApi.Validators.ResponseModels.PostTags
{
    public class PostTagResponseModel
    {
        public int Id { get; set; }
        public int PostId { get; set; }
        public int TagId { get; set; }
        public DataStatus Status { get; set; }
    }
}
