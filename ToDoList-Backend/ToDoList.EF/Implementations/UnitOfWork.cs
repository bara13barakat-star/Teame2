using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Core.Entities;
using ToDoList.Core.Interfaces;
using ToDoList.Core.Interfaces.Repositories;
using ToDoList.EF.Implementations.Repositories;

namespace ToDoList.EF.Implementations
{
    public class UnitOfWork(AppDbContext context) : IUnitOfWork
    {
        public IGenericRepository<User> UserRepository { get; set; } = new GenericRepository<User>(context);
        public IGenericRepository<RefreshToken> RefreshTokenReposiory { get; set; } = new GenericRepository<RefreshToken>(context);
        public IGenericRepository<ToDo> TaskRepository { get; set; } = new GenericRepository<ToDo>(context);
        public IGenericRepository<OtpEmail> OtpEmailRepository { get; set; } = new GenericRepository<OtpEmail>(context);

        public async Task<int> SaveChangesAsync()
        {
            return await context.SaveChangesAsync();
        }
    }
}
