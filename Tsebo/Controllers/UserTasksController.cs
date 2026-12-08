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

        [HttpGet("{username}")]
        public async Task<ActionResult<List<UserTaskResponse>>> GetAllTasks(string username)
        {
            var tasks = await applicationRepository.GetAllUserTasksAsync(username);
            return Ok(tasks);
        }

        [HttpGet]
        public async Task<ActionResult<UserTaskResponse>> GetTask([FromQuery] string username, [FromQuery] string conceptcode)
        {
            var task = await applicationRepository.GetUserTaskAsync(username, conceptcode);
            if (task == null){
                return NotFound($"Task with username {username} and concept code {conceptcode} not found.");
            }
            return Ok(task);
        }

        [HttpPost]
        public async Task<ActionResult<UserTaskResponse>> SaveNewTask(UserTaskRequest NewTask)
        {
            var createdTask = await applicationRepository.SaveUserTaskAsync(NewTask);

            if (createdTask == null)
            {
                return Conflict($"Task with the username {NewTask.Username} and concept code {NewTask.ConceptCode} already exists.");
            }

            return CreatedAtAction("GetTask", new { username = createdTask.Username, conceptcode = NewTask.ConceptCode }, createdTask);
        }

        [HttpDelete("{username}")]
        public async Task<IActionResult> DeleteAllTasks(string username)
        {
            var result = await applicationRepository.DeleteAllUserTasksAsync(username);
            if (!result)
            {
                return NotFound($"User with username {username} not found.");
            }
            return NoContent();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteTask([FromQuery] string username, [FromQuery] string conceptcode)
        {
            var result = await applicationRepository.DeleteUserTaskAsync(username, conceptcode);
            if (!result)
            {
                return NotFound($"Task with username {username} and concept code {conceptcode} not found.");
            }
            return NoContent();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateTask([FromQuery] string username, [FromQuery] string conceptcode, UserTaskRequest taskUpdate)
        {
            var result = await applicationRepository.UpdateUserTaskAsync(username, conceptcode, taskUpdate);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}