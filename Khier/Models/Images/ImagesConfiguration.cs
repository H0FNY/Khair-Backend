using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Khier.Models
{
    public class ImagesConfiguration : IEntityTypeConfiguration<Images>
    {
        public void Configure(EntityTypeBuilder<Images> builder)
        {
            builder.HasKey(i => i.Id);
            builder.Property(i => i.ImageUrl)
                .IsRequired()
                .HasMaxLength(500);

            builder.HasOne(i => i.CaseEntity)
                .WithMany(c => c.Images)
                .HasForeignKey(i => i.CaseEntityId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
