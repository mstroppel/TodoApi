using TodoApi.Features.TodoItems.Models;

namespace TodoApi.Features.TodoItems.Services;

public interface ITodoService
{
    Task<List<TodoItem>> GetAllAsync();
    Task<TodoItem?> GetByIdAsync(long id);
    Task<bool> UpdateAsync(long id, TodoItem todoItem);
    Task<bool> CompleteAsync(long id);
    Task<TodoItem> CreateAsync(TodoItem todoItem);
    Task<bool> DeleteAsync(long id);
}
