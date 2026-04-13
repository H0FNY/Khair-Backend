using Khier.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Khier
{
    public class KhierContext : IdentityDbContext<User>
    {
        public KhierContext(DbContextOptions<KhierContext> options) : base(options) { }

        public DbSet<CaseEntity> Cases { get; set; }
        public DbSet<Aid> Aids { get; set; }
        public DbSet<Images> Images { get; set; }
        public DbSet<House> Houses { get; set; }
        public DbSet<Income> Incomes { get; set; }
        public DbSet<Spend> Spends { get; set; }
        public DbSet<Phone> Phones { get; set; }
        public DbSet<Families> Families { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            

            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new CaseEntityConfiguration());
            modelBuilder.ApplyConfiguration(new AidConfiguration());
            modelBuilder.ApplyConfiguration(new ImagesConfiguration());
            modelBuilder.ApplyConfiguration(new HouseConfiguration());
            modelBuilder.ApplyConfiguration(new IncomeConfiguration());
            modelBuilder.ApplyConfiguration(new SpendConfiguration());
            modelBuilder.ApplyConfiguration(new PhoneConfiguration());
            modelBuilder.ApplyConfiguration(new FamiliesConfiguration());

            // call base to configure Identity tables first
            base.OnModelCreating(modelBuilder);
        }

    }
}
