using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Core.DTOs.Request.Tasks;
using ToDoList.Core.DTOs.Response;
using ToDoList.Core.DTOs.Response.Tasks;

namespace ToDoList.Core.Interfaces.Services
{
    public interface ITaskService
    {
        public Task<Result<IEnumerable<TaskDto>>> GetAllTasks(int userId , int pageNum , int pageSize);
        public Task<Result<TaskDto>> GetTask(int userId , int Id);
        public Task<Result<int>> AddTask(int userId, TaskReqDto taskDto);
        public Task<Result<bool>> DeleteTask(int userId, int taskId);
        public Task<Result<bool>> UpdateTask(int userId, int taskId,TaskReqDto taskReqDto);
        
    }
}
