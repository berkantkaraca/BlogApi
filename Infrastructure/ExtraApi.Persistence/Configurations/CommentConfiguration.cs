using ExtraApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExtraApi.Persistence.Configurations
{
    public class CommentConfiguration : BaseConfiguration<Comment>
    {
        public override void Configure(EntityTypeBuilder<Comment> builder)
        {
            base.Configure(builder);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.AuthorName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Text)
                .IsRequired();

            builder.Property(x => x.CommentApproveStatus)
                .IsRequired();

            builder.Property(x => x.CreatedDate)
                .IsRequired();

            // Post ilişkisi
            builder.HasOne(x => x.Post)
                .WithMany(x => x.Comments)
                .HasForeignKey(x => x.PostId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
