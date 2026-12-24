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
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(p => p.Id);

            // Ürün adı zorunlu ve max 150 karakter.
            builder.Property(p => p.Name).IsRequired().HasMaxLength(150);

            // Slug zorunlu, max 180 karakter ve unique
            builder.Property(p => p.Slug).IsRequired().HasMaxLength(180);

            builder.HasIndex(p => p.Slug).IsUnique();

            
            builder.Property(p => p.Origin).HasMaxLength(100);

            builder.Property(p => p.AllergenWarning).HasMaxLength(500);

            // --- İLİŞKİ KURALI (One-to-Many) ---
            // Bir ürünün bir kategorisi vardır (HasOne), bir kategorinin çok ürünü vardır (WithMany).
            // OnDelete(DeleteBehavior.Restrict): İçinde ürün olan bir kategori yanlışlıkla silinmeye çalışılırsa
            // veritabanı buna izin vermez (Cascade olsa tüm ürünler de silinirdi, bunu engelliyoruz).
            builder.HasOne(p => p.Category)
                   .WithMany(c => c.Products)
                   .HasForeignKey(p => p.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
