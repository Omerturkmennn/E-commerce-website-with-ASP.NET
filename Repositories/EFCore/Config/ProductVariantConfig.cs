using Microsoft.EntityFrameworkCore;
using Entities.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Repositories.EFCore.Config
{
    public class ProductVariantConfig : IEntityTypeConfiguration<ProductVariant>
    {
        public void Configure(EntityTypeBuilder<ProductVariant> builder)
        {
            builder.HasKey(pv => pv.Id);

            // Gramaj / paket etiketi zorunlu (50 gr 100gr)
            builder.Property(pv => pv.Label)
                   .IsRequired()
                   .HasMaxLength(50);

            // SKU (Stok Kodu) zorunlu ve tüm veritabanında benzersiz olmalı
            builder.Property(pv => pv.Sku)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.HasIndex(pv => pv.Sku)
                   .IsUnique();

            // Parasal alanlar için veritabanı tipi: decimal(18, 2) -> Örn: 1250.50
            builder.Property(pv => pv.Price)
                   .HasPrecision(18, 2);

            builder.Property(pv => pv.DiscountPrice)
                   .HasPrecision(18, 2);

            // --- İLİŞKİ KURALI ---
            // 1 Ürünün birden fazla Varyantı vardır
            // DeleteBehavior.Cascade: Eğer bir product veritabanından kalıcı silinirse,
            // ona bağlı gramaj/paket seçenekleri de silinir
            builder.HasOne(pv => pv.Product)
                   .WithMany(p => p.Variants)
                   .HasForeignKey(pv => pv.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
