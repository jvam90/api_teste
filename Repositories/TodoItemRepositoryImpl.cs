using api.Database;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories
{
    public class TodoItemRepositoryImpl : TodoItemRepository
    {
        private readonly AppDbContext appDbContext;

        public TodoItemRepositoryImpl(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }
        public async Task<TodoItem> AddTodoItem(TodoItem todoItem)
        {
            var result = await appDbContext.TodoItems.AddAsync(todoItem);
            await appDbContext.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<IEnumerable<TodoItem>> GetTodoItems()
        {
            return await appDbContext.TodoItems.ToListAsync();
        }
    }
}
