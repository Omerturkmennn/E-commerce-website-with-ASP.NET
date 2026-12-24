using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models
{
    // Bu sınıf sadece diğer tabloların (Category, Product vb.) miras alması için bir şablon olacak
    public abstract class BaseEntity
    {
        // EF Core, ismi "Id" olan özelliği otomatik olarak Primary Key ve otomatik artan yapar
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; }
      
        // soft delete yapılacak
        public bool IsDeleted { get; set; } = false;

    }
}
