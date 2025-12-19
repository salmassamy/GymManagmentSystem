using GymManagmentDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Data.Configration
{
    internal class PlaneConfigration : IEntityTypeConfiguration<Plane>
    {
     

        public void Configure(EntityTypeBuilder<Plane> builder)
        {
           builder.Property(x => x.Name).HasColumnType("varchar").HasMaxLength(20);
              builder.Property(x => x.discription).HasColumnType("varchar").HasMaxLength(200);
           builder.Property(x=>x.price).HasPrecision(10,2);
            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("PlaneDurationCheck", "durationDays Between 1 and 365");

            });
        }
    }
}
