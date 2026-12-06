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

        [HttpGet("/{username : string}")]
        public async Task<ActionResult<List<UserTasks>>> GetAllTasks(string username)
        {
            var tasks = await applicationRepository.GetAllUserTasksAsync(username);
            return Ok(tasks);
        }

        [HttpGet]
        public async Task<ActionResult<UserTasks>> GetTask([FromQuery] string username, [FromQuery] string conceptCode)
        {
            throw new NotImplementedException();
        }

        [HttpPost]
        public async Task<ActionResult<UserTasks>> SaveNewTask(UserTaskRequest NewTask)
        {
            throw new NotImplementedException();
        }

        [HttpDelete("/{username : string}")]
        public async Task<IActionResult> DeleteAllTasks(string username)
        {
            throw new NotImplementedException();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteTask([FromQuery] string username, [FromQuery] string conceptCode)
        {
            throw new NotImplementedException();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateTask([FromQuery] string username, [FromQuery] string conceptCode, UserTaskRequest taskUpdate)
        {
            throw new NotImplementedException();
        }
    }
}
