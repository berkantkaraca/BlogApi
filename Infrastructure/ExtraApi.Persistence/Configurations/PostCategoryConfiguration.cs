using ExtraApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExtraApi.Persistence.Configurations
{
    public class PostCategoryConfiguration : BaseConfiguration<PostCategory>
    {
        public override void Configure(EntityTypeBuilder<PostCategory> builder)
        {
            base.Configure(builder);

            builder.HasKey(x => x.Id);

            builder.HasIndex(x => new { x.PostId, x.CategoryId })
                .IsUnique();

            builder.HasOne(x => x.Post)
                .WithMany(x => x.PostCategories)
                .HasForeignKey(x => x.PostId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Category)
                .WithMany(x => x.PostCategories)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
