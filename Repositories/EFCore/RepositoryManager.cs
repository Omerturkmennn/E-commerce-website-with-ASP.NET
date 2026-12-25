using Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.EFCore
{
    public class RepositoryManager : IRepositoryManager
    {
        private readonly RepositoryContext _context;

        // Lazy<T>: Uygulama her istekte tüm repository'leri boşuna bellekte oluşturmasın;
        // sadece biri "_manager.Category" dediğinde o an oluşturulsun diye kullanılır
        private readonly Lazy<ICategoryRepository> _categoryRepository;

        public RepositoryManager(RepositoryContext context)
        {
            _context = context;

            _categoryRepository = new Lazy<ICategoryRepository>(() => new CategoryRepository(_context));
        }

        public ICategoryRepository Category => _categoryRepository.Value;

        public Task SaveAsync() => _context.SaveChangesAsync();
        
    }
}
