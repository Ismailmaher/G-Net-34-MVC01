using G_Net_34_MVC01.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_Net_34_MVC01.Configrations
{
    public class PlanConfigrations : Microsoft.EntityFrameworkCore.IEntityTypeConfiguration<Plan>
    {
       public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p => p.CreatedAt).HasDefaultValueSql("GETDATE()");
            //builder.HasKey(p => p.Id);
            builder.Property(p => p.Name)
               .HasMaxLength(100).HasColumnType("varchar(100)");


            builder.Property(p => p.Description).HasMaxLength(200);


            //builder.Property(p => p.DurationDays).IsRequired();
            builder.Property(p => p.Price).HasPrecision(10, 2);
            //builder.Property(p => p.IsActive).IsRequired();
            builder.ToTable(Tb => {
                Tb.HasCheckConstraint("PlanDurationCheck", "DurationDays Between 1 AND 365");


            });
           
        }
    }


}
