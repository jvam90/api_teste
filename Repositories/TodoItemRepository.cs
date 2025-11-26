using api.Models;

namespace api.Repositories
{
    public interface TodoItemRepository
    {
        Task<IEnumerable<TodoItem>> GetTodoItems();
        Task<TodoItem> AddTodoItem(TodoItem todoItem);
    }
}
