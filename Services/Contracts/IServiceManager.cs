using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Contracts
{
    public interface IServiceManager
    {
        // Controller'lar tüm servislere burdan ulaşcak
        ICategoryService CategoryService { get; }
    }
}
