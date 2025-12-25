using ExtraApi.Domain.Enums;

namespace ExtraApi.Validators.ResponseModels.PostCategories
{
    public class PostCategoryResponseModel
    {
        public int Id { get; set; }
        public int PostId { get; set; }
        public int CategoryId { get; set; }
        public DataStatus Status { get; set; }
    }
}
