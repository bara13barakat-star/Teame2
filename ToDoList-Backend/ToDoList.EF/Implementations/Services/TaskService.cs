using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Core.DTOs.Request.Tasks;
using ToDoList.Core.DTOs.Response;
using ToDoList.Core.DTOs.Response.Tasks;
using ToDoList.Core.Entities;
using ToDoList.Core.Interfaces;
using ToDoList.Core.Interfaces.Services;

namespace ToDoList.EF.Implementations.Services
{
    public class TaskService(IUnitOfWork unitOfWork) : ITaskService
    {
        public async Task<Result<int>> AddTask(int userId, TaskReqDto taskDto)
        {
            var task=new ToDo { DeliveryDate=taskDto.DeliveryDate,Description=taskDto.Description,Name=taskDto.Name,Priority=taskDto.Priority,UserId=userId};
            await unitOfWork.TaskRepository.AddAsync(task);
            await unitOfWork.SaveChangesAsync();
            return new Result<int>(task.Id,"Added successfully");
              
        }

        public async Task<Result<bool>> DeleteTask(int userId, int taskId)
        {
            var result=await unitOfWork.TaskRepository.DeleteAsync(x => x.Id == taskId && x.UserId == userId);
            if (result > 0)
                return new(true, "Deleted Successfully");
            return new("Task is not found");
        }

        public async Task<Result<IEnumerable<TaskDto>>> GetAllTasks(int userId, int pageNum, int pageSize)
        {
            var result = await unitOfWork.TaskRepository.GetWhere(x => x.UserId == userId).Skip((pageNum - 1) * pageSize).Take(pageSize).Select(x=>new TaskDto() { Id=x.Id,DeliveryDate=x.DeliveryDate,Description=x.Description,Name=x.Name,Priority=x.Priority.ToString()}).AsNoTracking().ToListAsync();
            return new (result);
        }

        public async Task<Result<TaskDto>> GetTask(int userId, int Id)
        {
            var result = await unitOfWork.TaskRepository.GetWhere(x =>x.Id==Id&& x.UserId == userId).Select(x => new TaskDto() { Id = x.Id, DeliveryDate = x.DeliveryDate, Description = x.Description, Name = x.Name, Priority = x.Priority.ToString() }).AsNoTracking().FirstOrDefaultAsync();
            if (result is null)
                return new("Task is not found");
            return new(result);
        }

        public async Task<Result<bool>> UpdateTask(int userId, int taskId, TaskReqDto taskReqDto)
        {
            var task = await unitOfWork.TaskRepository.GetWhere(x => x.Id == taskId && x.UserId == userId).FirstOrDefaultAsync();
            if (task is null)
                return new("Task is not found");
            task.Priority=taskReqDto.Priority;
            task.Description=taskReqDto.Description;
            task.Name=taskReqDto.Name;
            task.Priority=taskReqDto.Priority;
            task.DeliveryDate = taskReqDto.DeliveryDate;
            unitOfWork.TaskRepository.Update(task);
            await unitOfWork.SaveChangesAsync();
            return new(true,"Update Successfully");
        }

    }
}
