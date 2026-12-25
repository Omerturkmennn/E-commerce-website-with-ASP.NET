using Entities.Models;
using Services.Contracts;
using Repositories.Contracts;

namespace Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IRepositoryManager _manager;

        public CategoryService(IRepositoryManager manager)
        {
            _manager=manager;
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync(bool trackChanges)
        {
           return await _manager.Category.GetAllCategoriesAsync(trackChanges);
        }

        public async Task<Category> GetCategoryByIdAsync(int id, bool trackChanges)
        {
            var category = await _manager.Category.GetCategoryByIdAsync(id, trackChanges);

            if (category == null) 
            {
                throw new Exception($"Id'si {id} olan kategori bulunamadı.");
            }
            
            return category;
        }
    }
}
