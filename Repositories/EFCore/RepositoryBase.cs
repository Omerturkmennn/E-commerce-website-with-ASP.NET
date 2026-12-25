using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.EFCore
{
    // "where T : class"  T yerine sadece sınıf verilebileceğini garanti eder.
    public abstract class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        protected readonly RepositoryContext _context;
        protected RepositoryBase(RepositoryContext context)
        {
            _context=context;
        }
        public void Create(T entity)
        {
            _context.Set<T>().Add(entity);
        }

        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
        }

        public IQueryable<T> FindAll(bool trackChanges)
        {
            //asnotrack : veriyi değiştirmicem boşuna takip etme
            if (!trackChanges) 
                return _context.Set<T>().AsNoTracking();

            else // trackChanges == true
                return _context.Set<T>();

        }

        //şarta göre getiren metod
        public IQueryable<T> FindByCondition(System.Linq.Expressions.Expression<Func<T, bool>> expression, bool trackChanges)
        {
            if (!trackChanges)
                return _context.Set<T>().Where(expression).AsNoTracking();

            else
                return _context.Set<T>().Where(expression);//expression dışarıdan gönderilen filtre şartıdır
        }

        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
        }
    }
}
