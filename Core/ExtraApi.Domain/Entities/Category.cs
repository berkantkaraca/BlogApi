namespace ExtraApi.Domain.Entities
{
    /// <summary>
    /// Yazıları sınıflandırmak için kullanılır.
    /// </summary>
    public class Category : BaseEntity
    {
        public string Name { get; set; }
        public string? Description { get; set; }

        //Relations
        public virtual ICollection<PostCategory> PostCategories { get; set; }
    }
}
