using Microsoft.EntityFrameworkCore;
using Repositories.EFCore;
using Repositories.Contracts;
using Repositories.EFCore;
using Services;
using Services.Contracts;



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

        // Her HTTP isteği (request) için 1 adet RepositoryManager üretir, istek bitince bellekten temizler (AddScoped).
        public static void ConfigureRepositoryManager(this IServiceCollection services)
        {
            services.AddScoped<IRepositoryManager, RepositoryManager>();
        }

        // Her HTTP isteği için 1 adet ServiceManager üretir.
        public static void ConfigureServiceManager(this IServiceCollection services)
        {
            services.AddScoped<IServiceManager, ServiceManager>();
        }








    }
}
