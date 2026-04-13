using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Khier.Models
{
    public class SpendConfiguration : IEntityTypeConfiguration<Spend>
    {
        public void Configure(EntityTypeBuilder<Spend> builder)
        {
            builder.HasKey(s => s.Id);

             builder.HasOne(s => s.CaseEntity)
                 .WithMany(c => c.Spends)
                 .HasForeignKey(s => s.CaseEntityId)
                 .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
