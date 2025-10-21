using TaskBoard.Core.Models;

namespace TaskBoard.Core.Repositories
{
  public interface ITaskRepository
  {
    Task<TaskItem> CreateAsync(TaskItem item);
    Task<TaskItem?> GetByIdAsync(int id);
    Task<IEnumerable<TaskItem>> GetAllAsync();
    Task<TaskItem?> UpdateAsync(TaskItem item);
    Task<bool> DeleteAsync(int id);
    Task<TaskItem?> AddImageAsync(int taskId, string imageUrl);
  }
}
