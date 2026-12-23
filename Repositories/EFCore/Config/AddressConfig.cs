using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.EFCore.Config
{
    public class AddressConfig : IEntityTypeConfiguration<Address>
    {
        public void Configure(EntityTypeBuilder<Address> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.UserId).IsRequired();
            builder.Property(a => a.Title).IsRequired().HasMaxLength(50);
            builder.Property(a => a.FullName).IsRequired().HasMaxLength(100);
            builder.Property(a => a.Phone).IsRequired().HasMaxLength(20);
            builder.Property(a => a.City).IsRequired().HasMaxLength(50);
            builder.Property(a => a.District).IsRequired().HasMaxLength(50);
            builder.Property(a => a.FullAddress).IsRequired().HasMaxLength(500);
            builder.Property(a => a.PostalCode).HasMaxLength(10);
        }
    }
}
