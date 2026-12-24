using Microsoft.EntityFrameworkCore;
using Repositories.EFCore;

namespace VitaminAl.Extensions
{
    public static class ServiceExtensions
    {
        public static void ConfigureDbContext(this IServiceCollection services, IConfiguration configuration)
        {
          
            services.AddDbContext<RepositoryContext>(options =>
                
                // configuration.GetConnectionString("DefaultConnection") komutu, User Secrets (secrets.json)
                // içindeki gerçek şifreli bağlantı cümlesini otomatik olarak okur.
                options.UseNpgsql(
                    configuration.GetConnectionString("DefaultConnection"),
                 
                    b => b.MigrationsAssembly("VitaminAl")
                ));
        }











    }
}
