using GymManagmentDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Data.Configration
{    internal class GymUserConfigration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(X => X.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(X => X.Email).HasColumnType("varchar").HasMaxLength(100);
            builder.Property(X => X.PhoneNumber).HasColumnType("varchar").HasMaxLength(11);
            builder.ToTable(tb =>
            {
                // التأكد من صيغة الإيميل
                tb.HasCheckConstraint("GFymUserValidEmailCheck", "Email LIKE '_%@_%._%'");

                // التأكد أن رقم التليفون أرقام فقط (لا يحتوي على أي رمز ليس من 0 لـ 9)
                tb.HasCheckConstraint("GFymUserValidPhoneCheck", "PhoneNumber NOT LIKE '%[^0-9]%'");
            });
            builder.HasIndex(x=>x.Email).IsUnique();
            builder.HasIndex(x => x.PhoneNumber).IsUnique();
            builder.OwnsOne(X => X.Address, addressBuilder =>
            {
                addressBuilder.Property(x => x.BuldingNumber).HasColumnName("BuldingNumber");
                addressBuilder.Property(x => x.City).HasColumnName("city").HasColumnType("varchar").HasMaxLength(30);
                addressBuilder.Property(x => x.Street).HasColumnName("street").HasColumnType("varchar").HasMaxLength(30);
            });//Owned Entity Configuration

        }

        }
    }

