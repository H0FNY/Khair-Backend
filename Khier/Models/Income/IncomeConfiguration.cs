using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Khier.Models
{
    public class IncomeConfiguration : IEntityTypeConfiguration<Income>
    {
        public void Configure(EntityTypeBuilder<Income> builder)
        {
            builder.HasKey(i => i.Id);

             builder.HasOne(i => i.CaseEntity)
                 .WithMany(c => c.Incomes)
                 .HasForeignKey(i => i.CaseEntityId)
                 .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
