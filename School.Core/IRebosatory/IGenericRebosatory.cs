using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using School.Core.Pagination;

namespace School.Core.IRebosatory
{
    public interface IGenericRebosatory<T> where T : class
    {
        Task<List<T>> GetAll(params Expression<Func<T, object>>[] includes);
        PagedList<T> GetAllPaginated(PaginationParameters paginationParameters, params Expression<Func<T, object>>[] includes);
        IQueryable<T> GetQueryable(params Expression<Func<T, object>>[] includes);
        Task<T> GetById(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);
        Task<List<T>> FindAll(Expression<Func<T, bool>> predicate);
        Task<T> checkId(int id);
        Task<bool> IsAlreadyManager(int id);
        Task Create(T item);
        void update(T item);
        void delete(T item);
        void Save();

    }
}
