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
    internal class MembershipConfigration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.Property(x => x.CreatedAt).HasColumnName("startDate") .HasDefaultValueSql("GEtDAtE()");
            builder.HasKey(x => new { x.MemberId, x.PlanId });
            builder.Ignore(x => x.Id);

        }
    }
}
