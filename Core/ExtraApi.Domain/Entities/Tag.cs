namespace ExtraApi.Domain.Entities
{
    /// <summary>
    /// Yazıları daha esnek şekilde sınıflandırmak için kullanılır.
    /// </summary>
    public class Tag : BaseEntity
    {
        public string Name { get; set; }

        //Relations
        public virtual ICollection<PostTag> PostTags { get; set; }
    }
}
