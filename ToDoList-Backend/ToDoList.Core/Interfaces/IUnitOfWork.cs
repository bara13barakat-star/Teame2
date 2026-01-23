using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Core.Entities;
using ToDoList.Core.Interfaces.Repositories;

namespace ToDoList.Core.Interfaces
{
    public interface IUnitOfWork
    {
        public IGenericRepository<User> UserRepository { get; set; }
        public IGenericRepository<RefreshToken> RefreshTokenReposiory { get; set; }
        public IGenericRepository<ToDo> TaskRepository { get; set; }
        public IGenericRepository<OtpEmail> OtpEmailRepository { get; set; }
        public Task<int> SaveChangesAsync();

    }
}
