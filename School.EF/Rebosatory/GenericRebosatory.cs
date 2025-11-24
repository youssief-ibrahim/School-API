using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using School.Core.IRebosatory;
using School.Core.Pagination;
using School.EF.Data;

namespace School.EF.Rebosatory
{
   public class GenericRebosatory<T> : IGenericRebosatory<T> where T : class
    {
        private readonly ApplicationDbContext context;
        public GenericRebosatory(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<List<T>> GetAll(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = context.Set<T>().AsNoTracking();
            if (query != null)
            {
                foreach (var include in includes)
                query = query.Include(include);
            }

            return await query.ToListAsync();

            //var res = await context.Set<T>().ToListAsync();
            //return res;
        }

        public IQueryable<T> GetQueryable(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = context.Set<T>().AsNoTracking();
            if (query != null)
            {
                foreach (var include in includes)
                    query = query.Include(include);
            }
            return query;
        }

        public PagedList<T> GetAllPaginated(PaginationParameters paginationParameters, params Expression<Func<T, object>>[] includes)
        {

            var query = GetQueryable();
            return  PagedList<T>.ToPagedList(query, paginationParameters.PageNumber, paginationParameters.PageSize);
        }
       

        public async Task<T> GetById(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
        {

            IQueryable<T> query = context.Set<T>();
            if (query != null)
            {
                foreach (var include in includes)
                    query = query.Include(include);
            }

            return await query.FirstOrDefaultAsync(predicate);
            //var res = await context.Set<T>().FindAsync(id);
            //return res;
        }

        public async Task<T> checkId(int id)
        {
            var res = await context.Set<T>().FindAsync(id);
            return res;
        }

        public async Task<bool> IsAlreadyManager(int id)
        {
            return await context.Departments.AnyAsync(d => d.InsManger == id);
        }

        public async Task<List<T>> FindAll(Expression<Func<T, bool>> predicate)
        {
            return await context.Set<T>().Where(predicate).ToListAsync();
        }

        public async Task Create(T item)
        {
            await context.Set<T>().AddAsync(item);
        }
        public void Save()
        {
            context.SaveChanges();
        }

        public void update(T item)
        {
            context.Set<T>().Update(item);
        }

        public void delete(T item)
        {
            context.Set<T>().Remove(item);
        }

       
    }
}
