using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList.Core.Interfaces.Repositories
{
    public interface IGenericRepository<T>
    {
   
        public IQueryable<T> GetWhere(Expression<Func<T, bool>> expression);
        public Task<int> DeleteAsync(Expression<Func<T,bool>>expression);
        public Task<bool>ExistsAsync(Expression<Func<T,bool>>expression);   
        public Task<int>CountAsync(Expression<Func<T,bool>>expression);
        public Task AddAsync(T item);
        public void Update(T item);
    }
}
