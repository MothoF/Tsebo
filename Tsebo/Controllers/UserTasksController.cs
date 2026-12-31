using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Contracts;
using Tsebo.DTOs;
using Tsebo.Entities;
using Tsebo.Services;

namespace Tsebo.Controllers
{
    [ApiController]
    [Route("/tasks")]
    public class UserTasksController : ControllerBase
    {
        private readonly IApplicationRepositoryService applicationRepository;

        public UserTasksController(IApplicationRepositoryService applicationRepository)
        {
            this.applicationRepository = applicationRepository;
        }

        [HttpGet("{userid}")]
        public async Task<ActionResult<List<UserTaskResponse>>> GetAllTasks(int userid)
        {
            var tasks = await applicationRepository.GetAllUserTasksAsync(userid);
            return Ok(tasks);
        }

        [HttpGet]
        public async Task<ActionResult<UserTaskResponse>> GetTask([FromQuery] int userid, [FromQuery] string conceptcode)
        {
            var task = await applicationRepository.GetUserTaskAsync(userid, conceptcode);
            return Ok(task);
        }

        [HttpPost]
        public async Task<ActionResult<UserTaskResponse>> SaveNewTask(UserTaskRequest NewTask)
        {
            var createdTask = await applicationRepository.SaveUserTaskAsync(NewTask);
            return CreatedAtAction("GetTask", new { userid = NewTask.UserId, conceptcode = NewTask.ConceptCode }, createdTask);
        }

        [HttpDelete("{userid}")]
        public async Task<IActionResult> DeleteAllTasks(int userid)
        {
            await applicationRepository.DeleteAllUserTasksAsync(userid);
            return NoContent();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteTask([FromQuery] int userid, [FromQuery] string conceptcode)
        {
            await applicationRepository.DeleteUserTaskAsync(userid, conceptcode);
            return NoContent();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateTask([FromQuery] int userid, [FromQuery] string conceptcode, UserTaskRequest taskUpdate)
        {
            await applicationRepository.UpdateUserTaskAsync(userid, conceptcode, taskUpdate);
            return NoContent();
        }
    }
}