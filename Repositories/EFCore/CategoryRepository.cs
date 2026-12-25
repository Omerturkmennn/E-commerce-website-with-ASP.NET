using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.EFCore
{
    public class CategoryRepository : RepositoryBase<Category>, ICategoryRepository
    {
        //DI ile gelen RepositoryContext'i ": base(context)" diyerek
        // üst sınıf olan RepositoryBase'e iletiyoruz.
        public CategoryRepository(RepositoryContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync(bool trackChanges)
        {
            return await FindAll(trackChanges)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(int id, bool trackChanges)
        {
            return await FindByCondition(c=>c.Id==id,trackChanges)
                .SingleOrDefaultAsync();
        }
    }
}
