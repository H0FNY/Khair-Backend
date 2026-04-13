using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Khier.Models
{
    public class AidConfiguration : IEntityTypeConfiguration<Aid>
    {
        public void Configure(EntityTypeBuilder<Aid> builder)
        {
            builder.HasKey(a => a.Id);
            
            builder.HasOne(a => a.CaseEntity)
                    .WithMany(c => c.Aids)
                    .HasForeignKey(a => a.CaseEntityId)
                    .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(a=>a.User)
                    .WithMany(u => u.Aids)
                    .HasForeignKey(a => a.UserId)
                    .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
