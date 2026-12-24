using Microsoft.EntityFrameworkCore;
using Repositories.EFCore;

namespace VitaminAl.Extensions
{
    public static class ServiceExtensions
    {
        public static void ConfigureDbContext(this IServiceCollection services, IConfiguration configuration)
        {

            //Uygulamaya "İleride bir sınıf senden RepositoryContext isterse, sen bunu otomatik üretip ona ver
            //(Dependency Injection)" dedik.IoC kaydı
            services.AddDbContext<RepositoryContext>(options =>

                //"Veritabanının nerede olduğunu ve şifresini git secrets.json içindeki DefaultConnection
                //satırından oku" dedik.
                options.UseNpgsql(
                    configuration.GetConnectionString("DefaultConnection"),
                 
                    b => b.MigrationsAssembly("VitaminAl")
                ));
        }











    }
}
