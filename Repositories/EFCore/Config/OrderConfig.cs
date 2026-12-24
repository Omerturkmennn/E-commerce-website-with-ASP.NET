using Microsoft.EntityFrameworkCore;
using Entities.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Repositories.EFCore.Config
{
    public class OrderConfig : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(o => o.Id);

            // Sipariş numarası zorunlu ve benzersiz (Örn: "VTM-20261223-001").
            builder.Property(o => o.OrderNumber)
                   .IsRequired()
                   .HasMaxLength(30);

            builder.HasIndex(o => o.OrderNumber)
                   .IsUnique();

            // Siparişi veren kullanıcının Id'si boş olamaz.
            builder.Property(o => o.UserId)
                   .IsRequired();

            // Parasal alanlarda  kuruş hassasiyeti: decimal(18, 2).
            builder.Property(o => o.TotalAmount)
                   .HasPrecision(18, 2);

            builder.Property(o => o.ShippingFee)
                   .HasPrecision(18, 2);

            // Teslimat adresi kopyası (SNAPSHOT) alanlarının zorunluluk ve karakter sınırları.
            builder.Property(o => o.ShippingFullName).IsRequired().HasMaxLength(100);
            builder.Property(o => o.ShippingPhone).IsRequired().HasMaxLength(20);
            builder.Property(o => o.ShippingCity).IsRequired().HasMaxLength(50);
            builder.Property(o => o.ShippingDistrict).IsRequired().HasMaxLength(50);
            builder.Property(o => o.ShippingFullAddress).IsRequired().HasMaxLength(500);
        }
    }
}
