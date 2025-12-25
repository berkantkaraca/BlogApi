using ExtraApi.Domain.Enums;

namespace ExtraApi.Domain.Entities
{
    /// <summary>
    /// Sistem üzerinde yayımlanan temel içerik birimidir.
    /// </summary>
    public class Post : BaseEntity
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string Excerpt { get; set; }
        public PostStatus PostStatus { get; set; }

        //Relations
        public virtual ICollection<PostCategory> PostCategories { get; set; }
        public virtual ICollection<PostTag> PostTags { get; set; }
        public virtual ICollection<Comment> Comments { get; set; }
    }
}
