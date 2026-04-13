using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Khier.Models
{
    public class PhoneConfiguration : IEntityTypeConfiguration<Phone>
    {
        public void Configure(EntityTypeBuilder<Phone> builder)
        {
            builder.HasKey(p => p.Id);
                builder.Property(p => p.PhoneNumber)
                    .IsRequired()
                    .HasMaxLength(11);
            builder.HasIndex(p => p.PhoneNumber).IsUnique();

            builder.HasOne(p => p.CaseEntity)
                    .WithMany(c => c.Phones)
                    .HasForeignKey(p => p.CaseEntityId)
                    .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
