using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Contracts
{
    // <T> : Bu interface'in herhangi bir Entity (Category, Product, Order vb.) ile çalışabilmesini sağlar
    public interface IRepositoryBase<T>
    {
        // IQueryable : Where,OrderBy gibi sorgu ifadelerini kullanabilmek için eklenir
        IQueryable<T> FindAll(bool trackChanges);

        // Belirli bir şarta göre kayıt getirir (Örn: p => p.Id == 5 veya p => p.CategoryId == 2).
        // Expression<Func<T, bool>>:yazdığımız lambda şartını EF Core'un SQL "WHERE" cümlesine çevirebilmesi için kullanılır.
        IQueryable<T> FindByCondition(Expression<Func<T, bool>> expression, bool trackChanges);
        void Create(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}
