using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models
{
    public class OrderItem : BaseEntity
    {
        // Foreign Key: Bu satırın hangi siparişe ait olduğu.
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        // Foreign Key: Müşterinin hangi ürün varyantını (gramaj/şişe) aldığı.
        public int ProductVariantId { get; set; }
        public ProductVariant ProductVariant { get; set; } = null!;

        // --- FİYAT VE İSİM KOPYASI (SNAPSHOT) ---
        // İleride ürünün adı veya fiyatı değişse bile bu faturadaki bilgi sabit kalır.
        public string ProductName { get; set; } = string.Empty;
        public string VariantLabel { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }

        // Bu varyanttan kaç adet alındığı.
        public int Quantity { get; set; }
    }
}
