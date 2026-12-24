using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models
{
    public class Address : BaseEntity
    {
        // Bu adres hangi kullanıcıya ait 
        // Kullanıcı id leri string tutulur
        public string UserId { get; set; } = string.Empty;

        // Adres başlığı (Örn: "Ev Adresim")
        public string Title { get; set; } = string.Empty;

        // Kargoyu teslim alacak kişinin adı soyadı 
        public string FullName { get; set; } = string.Empty;

        // Kargo firmasının ulaşabileceği telefon numarası
        public string Phone { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

        // İlçe 
        public string District { get; set; } = string.Empty;

        // Mahalle, sokak, bina ve daire numarasını içeren açık adres
        public string FullAddress { get; set; } = string.Empty;

        public string? PostalCode { get; set; }

        // Kullanıcının varsayılan (seçili gelen) adresi mi?
        // Ödeme ekranında her seferinde adres seçmekle uğraşmaması için kullanılır
        public bool IsDefault { get; set; } = false;
    }
}
