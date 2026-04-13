using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Khier.Models
{
    public class FamiliesConfiguration : IEntityTypeConfiguration<Families>
    {
        public void Configure(EntityTypeBuilder<Families> builder)
        {
            builder.HasKey(f => f.Id);
                builder.Property(f => f.Name).IsRequired().HasMaxLength(100);
                builder.Property(f => f.SSNID).IsRequired().HasMaxLength(14);
                builder.HasIndex(f => f.SSNID).IsUnique();
                builder.Property(f => f.Education).HasMaxLength(50);
                builder.Property(f => f.Work).HasMaxLength(50);
                builder.Property(f => f.Status).HasMaxLength(20);
    
                builder.HasOne(f => f.CaseEntity)
                        .WithMany(c => c.Families)
                        .HasForeignKey(f => f.CaseEntityId)
                        .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
