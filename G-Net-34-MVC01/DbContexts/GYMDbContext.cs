using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using G_Net_34_MVC01.Models;
namespace G_Net_34_MVC01.DbContexts
{
    public class GYMDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer($"Server=.;Database=GYMG_Net_34_MVC01;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        public DbSet<Plan> Plans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration<Plan>(new Configrations.PlanConfigrations());
        }
    }
}
