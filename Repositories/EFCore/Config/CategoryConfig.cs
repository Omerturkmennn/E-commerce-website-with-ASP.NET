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
    //bu sınıfla veritabanı tablo kurallarını belirliyoruz
    public class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
           //primary keyin Id alanı olduğunu açıkça belirtildi
            builder.HasKey(c => c.Id);

            // Name kolonu zorunlu ve en fazla 100 karakter
            builder.Property(c => c.Name) .IsRequired() .HasMaxLength(100);

          
            builder.Property(c => c.Slug).IsRequired() .HasMaxLength(120);

            // Veritabanında aynı Slug'a sahip iki kategori olamasın 
            builder.HasIndex(c => c.Slug).IsUnique();

            // Description isteğe bağlı  ama girilirse en fazla 500 karakter olsun
            builder.Property(c => c.Description).HasMaxLength(500);

            // --- SEED DATA (BAŞLANGIÇ VERİLERİ) ---
            // Veritabanı ilk oluştuğunda Vitamin Al aktarının temel kategorileri hazır gelsin.
            // DİKKAT: HasData içinde "DateTime.UtcNow" kullanılmaz; çünkü her build'de tarih değişeceği için
            // EF Core sürekli yeni migration üretmek ister. Bu yüzden sabit bir UTC tarih verilir
            var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            builder.HasData(
                new Category { Id = 1, Name = "Baharatlar", Slug = "baharatlar", Description = "Taze ve doğal yöresel baharatlar", CreatedAt = seedDate },
                new Category { Id = 2, Name = "Doğal Yağlar", Slug = "dogal-yaglar", Description = "Soğuk sıkım ve uçucu bitkisel yağlar", CreatedAt = seedDate },
                new Category { Id = 3, Name = "Bitki Çayları", Slug = "bitki-caylari", Description = "Doğal kurutulmuş bitki ve meyve çayları", CreatedAt = seedDate },
                new Category { Id = 4, Name = "Doğal Sabunlar", Slug = "dogal-sabunlar", Description = "El yapımı bitkisel sabunlar", CreatedAt = seedDate }
                
                );
        }
    }
}
