namespace Entities.Models
{
    public class ProductVariant : BaseEntity
    {
        // gramaj etiketi (Örn: "100 gr", "250 gr", "50 ml Şişe", "60 Kapsül").
        public string Label { get; set; } = string.Empty;

        // Stok Takip Kodu (SKU - Stock Keeping Unit). yani her varyantın unique kodu
        public string Sku { get; set; } = string.Empty;

        public decimal Price { get; set; }

        // İndirimli fiyat (indirim yoksa null kalır)
        public decimal? DiscountPrice { get; set; }

        // Bu spesifik gramajdan/paketten depoda kaç adet kaldığı.
        public int StockQuantity { get; set; }

        // --- İLİŞKİLER ---

        // Foreign Key: Bu varyantın hangi ana ürüne ait olduğunu gösterir
        public int ProductId { get; set; }

        // Navigation Property: Varyant üzerinden ana ürüne erişmek için (Örn: variant.Product.Name).
        public Product Product { get; set; } = null!;
    }
}
