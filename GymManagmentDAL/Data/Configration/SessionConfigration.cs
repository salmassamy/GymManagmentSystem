using GymManagmentDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Data.Configration
{
    internal class SessionConfigration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("SessionCapactyCheck", "Capacty Between 1 AND 25");
                tb.HasCheckConstraint("SessionEndDateCheck", "EndDate > StartDate");


            });
            builder.HasOne(X=>X.SessionCategory).WithMany(X=>X.Sessions).HasForeignKey(X=>X.CategoryId);
            builder.HasOne(X=>X.SessionTrainer).WithMany(X=>X.TrainerSession).HasForeignKey(X=>X.TrainerId);

        }
    }
}
