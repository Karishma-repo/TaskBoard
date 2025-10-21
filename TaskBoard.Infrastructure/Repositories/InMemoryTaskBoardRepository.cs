using System.Collections.Concurrent;
using TaskBoard.Core.Models;

namespace TaskBoard.Infrastructure.Repositories
{
  public class InMemoryTaskBoardRepository
  {
    private readonly ConcurrentDictionary<int, TaskColumn> _columns = new();
    private int _columnIdCounter = 0;

    private readonly InMemoryTaskRepository _taskRepo = new(); // reuse existing task repo

    // Add a new column
    public Task<TaskColumn> AddColumnAsync(string name)
    {
      var column = new TaskColumn
      {
        Id = Interlocked.Increment(ref _columnIdCounter),
        Name = name
      };
      _columns[column.Id] = column;
      return Task.FromResult(column);
    }

    // Get all columns
    public Task<IEnumerable<TaskColumn>> GetAllColumnsAsync()
    {
      return Task.FromResult(_columns.Values.AsEnumerable());
    }

    // Add a task to a column
    public async Task<TaskItem?> AddTaskToColumnAsync(int columnId, TaskItem task)
    {
      if (!_columns.TryGetValue(columnId, out var column)) return null;

      var createdTask = await _taskRepo.CreateAsync(task);
      column.Tasks.Add(createdTask);
      return createdTask;
    }

    public Task<bool> MoveTaskAsync(int taskId, int fromColumnId, int toColumnId)
    {
      if (!_columns.TryGetValue(fromColumnId, out var fromColumn)) return Task.FromResult(false);
      if (!_columns.TryGetValue(toColumnId, out var toColumn)) return Task.FromResult(false);

      var task = fromColumn.Tasks.FirstOrDefault(t => t.Id == taskId);
      if (task == null) return Task.FromResult(false);

      fromColumn.Tasks.Remove(task);
      toColumn.Tasks.Add(task);

      return Task.FromResult(true);
    }

    public IEnumerable<TaskItem> GetSortedTasksInColumn(int columnId)
    {
      if (!_columns.TryGetValue(columnId, out var column)) return Enumerable.Empty<TaskItem>();

      // Sort: Favorited tasks first, then alphabetically by Name
      return column.Tasks
                   .OrderByDescending(t => t.IsFavorite) // favorites first
                   .ThenBy(t => t.Name, StringComparer.OrdinalIgnoreCase)
                   .ToList();
    }


  }

}
