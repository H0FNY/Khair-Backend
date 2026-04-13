using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Khier.Models
{
    public class CaseEntityConfiguration : IEntityTypeConfiguration<CaseEntity>
    {
        public void Configure(EntityTypeBuilder<CaseEntity> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.Property(c => c.SSNID).IsRequired().HasMaxLength(14);
            builder.HasCheckConstraint("CK_Case_SSNID", "LEN(SSNID) = 14 AND SSNID NOT LIKE '%[^0-9]%'");
            builder.HasIndex(c => c.SSNID).IsUnique();
            builder.Property(c => c.Address).HasMaxLength(200);
            builder.Property(c => c.Education).HasMaxLength(50);
            builder.Property(c => c.Work).HasMaxLength(50);
            builder.Property(c => c.Status).HasMaxLength(20);
            builder.HasIndex(c => c.Status);
            builder.Property(c => c.Category).HasMaxLength(50);
            builder.Property(c => c.Need).HasMaxLength(200);

            builder.HasOne(c => c.User)
                .WithMany(u => u.Cases)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.House)
                .WithOne(h => h.CaseEntity)
                .HasForeignKey<House>(h => h.CaseEntityId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
