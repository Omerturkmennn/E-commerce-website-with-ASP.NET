using Entities.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.EFCore
{
    //uygulaman ile veritabanı arasındaki tüm iletişimi yöneten ana köprü sınıf
    // Veritabanı bağlantısını, sorguları ve değişikliklerin kaydedilmesini (SaveChanges) bu sınıf yönetir
    //Veritabanından çektiğin bir nesneyi hafızada izler(trackChanges)
    public class RepositoryContext : DbContext 
    {
        //Program.cs te verilecek ayarları (örneğin "PostgreSQL kullan" ve "Connection String şudur")
        // "options" parametresiyle alıp, ": base(options)" diyerek üst sınıf olan DbContext'e iletiyoruz.
        public RepositoryContext(DbContextOptions<RepositoryContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Address> Addresses => Set<Address>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // DbContext varsayılan ayarlarını kaybetmemek için  base metodunu cagrılır
            base.OnModelCreating(modelBuilder);

            // Configuration (Fluent API) dosyalarını tek tek elle eklemek yerine bu assembly (Repositories projesi)
            // içindeki tüm config sınıflarını otomatik olarak bulup uygulamasını söylüyoruz.
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(RepositoryContext).Assembly);
        }
    }
}
