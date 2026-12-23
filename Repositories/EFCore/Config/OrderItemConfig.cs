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
    public class OrderItemConfig : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.HasKey(oi => oi.Id);

            // Sipariş anındaki ürün adı ve varyant etiketi kopyası.
            builder.Property(oi => oi.ProductName)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(oi => oi.VariantLabel)
                   .IsRequired()
                   .HasMaxLength(50);

            // Sipariş anındaki birim fiyat (decimal 18,2).
            builder.Property(oi => oi.UnitPrice)
                   .HasPrecision(18, 2);

            // Sipariş silinirse içindeki kalemler de silinir (Cascade).
            builder.HasOne(oi => oi.Order)
                   .WithMany(o => o.OrderItems)
                   .HasForeignKey(oi => oi.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            //  Daha önce sipariş edilmiş bir ürün varyantı veritabanından silinmeye çalışılırsa
            // eski sipariş geçmişi bozulmasın diye DeleteBehavior.Restrict ile silmeyi engelliyoruz.
            builder.HasOne(oi => oi.ProductVariant)
                   .WithMany()
                   .HasForeignKey(oi => oi.ProductVariantId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
