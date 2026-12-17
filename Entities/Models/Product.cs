using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }=string.Empty;
        public string Slug { get; set; }=string.Empty ;
        
        //ürünün genel açıklaması
        public string? Description { get; set; }

        // Kullanım talimatı 
        public string? UsageInstructions { get; set; }

        // Ürünün menşei / yöresi (antep mugla vs)
        public string? Origin { get; set; }

        // Alerjen veya sağlık uyarısı (Örn: "Hamilelerin doktora danışarak tüketmesi önerilir.").
        public string? AllergenWarning { get; set; }

        // Ürün ana görsel URL'i (İleride dosya yükleme servisinden dönen link buraya yazılacak)
        public string? ImageUrl { get; set; }

        // --- İLİŞKİLER (FOREIGN KEY & NAVIGATION PROPERTIES) ---

        // Foreign Key : Bu ürünün hangi kategoriye ait olduğunu tutan Id.
        public int CategoryId { get; set; }

        // Navigation Property: Kod içinde "product.Category.Name" diyerek kategori bilgisine ulaşcaz
        // "= null!;"  C# derleyicisine "Bunu EF Core dolduracak, null uyarısı verme" der.
        public Category Category { get; set; } = null!;

        // 1 Ürünün birden fazla gramaj/paket seçeneği (100g, 250g, 1kg) olabilir (One-to-Many).
        // Boş  List ile başlatılıyo ki yeni ürün oluştururken NullReferenceException hatası vermesin
        public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
    }
}
