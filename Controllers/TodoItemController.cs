using api.Models;
using api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    [Authorize(Policy = "MinimumAgeRule")]
    public class TodoItemController : ControllerBase
    {
        private readonly TodoItemRepository todoItemRepository;
        private readonly ILogger<TodoItemController> logger;

        public TodoItemController(TodoItemRepository todoItemRepository, ILogger<TodoItemController> logger)
        {
            this.todoItemRepository = todoItemRepository;
            this.logger = logger;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult> GetTodoItems()
        {
            try
            {
                logger.LogInformation("Getting todo items from repository");
                return Ok(await todoItemRepository.GetTodoItems());
            }
            catch (Exception)
            {
                logger.LogError("Error getting todo items from repository");
                return StatusCode(StatusCodes.Status500InternalServerError,
                 "Error retrieving data from the database");
            }
        }

        [HttpPost]
        public async Task<ActionResult<TodoItemDto>> CreateTodoItem([FromBody] TodoItemDto itemDto)
        {
            try
            {
                var todo = new TodoItem
                {
                    Description = itemDto.Description
                };
                logger.LogInformation("Saving todo item in repository");
                var createdTodoItem = await todoItemRepository.AddTodoItem(todo);

                return CreatedAtAction(nameof(GetTodoItems),
                    new { id = createdTodoItem.Id }, createdTodoItem);
            }
            catch (Exception)
            {
                logger.LogError("Error saving todo item in repository");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error creating new todoitem record");
            }
        }
    }

}
