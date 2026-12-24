using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models
{

    public enum OrderStatus
    {
        Pending = 0,     // Sipariş oluşturuldu, ödeme bekleniyor
        Paid = 1,        // Ödeme alındı
        Preparing = 2,   // Aktarda paketleniyor / hazırlanıyor
        Shipped = 3,     // Kargoya verildi
        Delivered = 4,   // Müşteriye teslim edildi
        Cancelled = 5    // İptal edildi
    }
}
