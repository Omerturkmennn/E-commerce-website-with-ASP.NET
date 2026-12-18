using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models
{
    public class Order : BaseEntity
    {
        // Müşteriye göstereceğimiz  sipariş numarası (Örn: "VTM-20261217-001")
        public string OrderNumber { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;

        // Siparişin o anki durumu. Yeni oluşan her sipariş varsayılan olarak "Pending" (Beklemede) başlar.
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        // Siparişin toplam tutarı (ürün + kargo)
        public decimal TotalAmount { get; set; }

        // Kargo ücreti (Ücretsiz kargo kampanyasında 0 olabilir).
        public decimal ShippingFee { get; set; }

        // --- TESLİMAT ADRESİ KOPYASI (SNAPSHOT) ---
        // Kullanıcı ileride adres defterinden adresini silse bile, eski siparişin nereye gittiği kaybolmasın diye
        // teslimat adresini siparişin içine metin olarak kopyalanır
        public string ShippingFullName { get; set; } = string.Empty;
        public string ShippingPhone { get; set; } = string.Empty;
        public string ShippingCity { get; set; } = string.Empty;
        public string ShippingDistrict { get; set; } = string.Empty;
        public string ShippingFullAddress { get; set; } = string.Empty;

        // 1 Siparişin içinde birden fazla ürün kalemi (OrderItem) bulunur 
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
