using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Contracts
{
    // Tüm repository'lere tek bir noktadan erişmeyi ve değişiklikleri tek seferde kaydetmeyi sağlar
    public interface IRepositoryManager
    {
        
        // Kategori işlemlerine erişim kapısı 
        ICategoryRepository Category { get; }

        // Yapılan tüm Create/Update/Delete işlemlerini PostgreSQL'e tek bir transaction içinde kaydeder
        Task SaveAsync();
    }
}
