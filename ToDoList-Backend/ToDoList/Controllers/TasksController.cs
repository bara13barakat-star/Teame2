using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ToDoList.Core.DTOs.Request.Tasks;
using ToDoList.Core.DTOs.Response;
using ToDoList.Core.DTOs.Response.Tasks;
using ToDoList.Core.Interfaces.Services;
using ToDoList.EF.Implementations.Extentions;

namespace ToDoList.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TasksController(ITaskService taskService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<Result<IEnumerable<TaskDto>>>> GetAllTasks(int pageNum=1, int pageSize=10)
        {
            var id = User.GetUserId();
            if (id == -1)
                return Unauthorized();
            var result = await taskService.GetAllTasks(id, pageNum, pageSize);
            return result.Success?Ok(result):BadRequest(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Result<TaskDto>>>GetTask(int id)
        {
            var userId = User.GetUserId();
            if (userId == -1)
                return Unauthorized();
            var result = await taskService.GetTask(userId, id);
            return result.Success ? Ok(result) : BadRequest(result);
        }
        [HttpPost]
        public async Task<ActionResult<Result<bool>>>AddTask(TaskReqDto task)
        {
            var id = User.GetUserId();
            if(id ==-1) return Unauthorized();
            var result = await taskService.AddTask(id, task);
            return result.Success ? Ok(result) : BadRequest(result);


        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<Result<bool>>> DeleteTask(int id)
        {
            var userId = User.GetUserId();
            if (userId == -1)
                return Unauthorized();
            var result=await taskService.DeleteTask(userId, id);
            return result.Success ? Ok(result) : BadRequest(result);

        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Result<bool>>> UpdateTask(int id,TaskReqDto taskReqDto)
        {
            var userId = User.GetUserId();
            if (userId == -1)
                return Unauthorized();
            var result = await taskService.UpdateTask(userId, id,taskReqDto);
            return result.Success ? Ok(result) : BadRequest(result);

        }

    }
}
