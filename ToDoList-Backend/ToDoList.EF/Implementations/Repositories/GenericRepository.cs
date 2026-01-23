using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Core.Interfaces.Repositories;

namespace ToDoList.EF.Implementations.Repositories
{
    public class GenericRepository<T>(AppDbContext context) : IGenericRepository<T> where T : class
    {
        public async Task<int> DeleteAsync(Expression<Func<T, bool>> expression)
        {
            return await context.Set<T>().Where(expression).ExecuteDeleteAsync();
        }

        public IQueryable<T> GetWhere(Expression<Func<T, bool>> expression)
        {
            return context.Set<T>().Where(expression);
        }
        public async Task<bool> ExistsAsync(Expression<Func<T, bool>> expression)
        {
            return await context.Set<T>().AnyAsync(expression);
        }
        public async Task<int> CountAsync(Expression<Func<T, bool>> expression)
        {
            return await context.Set<T>().CountAsync(expression);
        }
        public async Task AddAsync(T item)
        {

           await context.Set<T>().AddAsync(item);
           
        }
        public void Update(T item)
        {
            context.Update(item);
        }


    }
}
