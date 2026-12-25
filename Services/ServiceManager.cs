using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ServiceManager : IServiceManager
    {
        private readonly Lazy<ICategoryService> _categoryService;

        public ServiceManager(IRepositoryManager repositoryManager)
        {
            _categoryService= new Lazy<ICategoryService>(() => new CategoryService(repositoryManager));
        }
        public ICategoryService CategoryService => _categoryService.Value;
    }
}
