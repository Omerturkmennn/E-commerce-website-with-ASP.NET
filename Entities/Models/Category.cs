using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models
{
    public class Category : BaseEntity
    {
        // "string.Empty" yazma sebebi C# nullable uyarısını önlemek ve boş string ile güvenli başlatmak
        public string Name { get; set; } = string.Empty;

        // URL'de görünecek SEO dostu isim: "bitki-caylari" gibi
        public string Slug { get; set; } = string.Empty;
        
        //Kategori açıklaması
        public string? Description { get; set; }


        // 1 Kategorinin birden fazla ürünü olabilir
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
