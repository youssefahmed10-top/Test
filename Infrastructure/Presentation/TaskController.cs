using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction.Contract;
using Shared.Dtos;

namespace Task.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskItemService _taskService;

        public TasksController(ITaskItemService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tasks = await _taskService.GetAllAsync();

            return Ok(tasks);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TaskRequestDto dto)
        {
            await _taskService.CreateTaskAsync(dto);

            return Ok(new
            {
                Message = "Task created successfully."
            });
        }
    }
}