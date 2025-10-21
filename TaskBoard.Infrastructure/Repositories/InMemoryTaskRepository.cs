using System.Collections.Concurrent;
using TaskBoard.Core.Models;
using TaskBoard.Core.Repositories;

namespace TaskBoard.Infrastructure.Repositories
{
  public class InMemoryTaskRepository : ITaskRepository
  {
    private readonly ConcurrentDictionary<int, TaskItem> _store = new();
    private int _idCounter = 0; // auto-increment counter

    public Task<TaskItem> CreateAsync(TaskItem item)
    {
      item.Id = Interlocked.Increment(ref _idCounter); // assign numeric ID
      item.CreatedAt = DateTimeOffset.UtcNow;
      _store[item.Id] = item;
      return Task.FromResult(item);
    }

    public Task<bool> DeleteAsync(int id)
    {
      return Task.FromResult(_store.TryRemove(id, out _));
    }

    public Task<IEnumerable<TaskItem>> GetAllAsync()
    {
      return Task.FromResult(_store.Values.AsEnumerable());
    }

    public Task<TaskItem?> GetByIdAsync(int id)
    {
      _store.TryGetValue(id, out var item);
      return Task.FromResult(item);
    }

    public Task<TaskItem?> UpdateAsync(TaskItem item)
    {
      if (!_store.ContainsKey(item.Id)) return Task.FromResult<TaskItem?>(null);
      item.UpdatedAt = DateTimeOffset.UtcNow;
      _store[item.Id] = item;
      return Task.FromResult<TaskItem?>(item);
    }
    public Task<TaskItem?> AddImageAsync(int taskId, string imageUrl)
    {
      if (!_store.TryGetValue(taskId, out var task)) return Task.FromResult<TaskItem?>(null);

      task.ImageUrls.Add(imageUrl);
      task.UpdatedAt = DateTimeOffset.UtcNow;
      _store[taskId] = task;
      return Task.FromResult<TaskItem?>(task);
    }


  }
}
