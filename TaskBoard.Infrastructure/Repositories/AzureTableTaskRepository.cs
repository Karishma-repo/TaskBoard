using Azure.Data.Tables;
using TaskBoard.Core.Models;
using TaskBoard.Core.Repositories;

namespace TaskBoard.Infrastructure.Repositories
{
  public class AzureTableTaskRepository : ITaskRepository
  {
    private readonly TableClient _table;

    public AzureTableTaskRepository(string storageConnectionString, string tableName = "TaskBoard")
    {
      var serviceClient = new TableServiceClient(storageConnectionString);
      _table = serviceClient.GetTableClient(tableName);
      _table.CreateIfNotExists();
    }

    private TableEntity ToEntity(TaskItem item)
    {
      var entity = new TableEntity
      {
        PartitionKey = item.CreatedAt.ToString("yyyy-MM-dd"),
        RowKey = item.Id.ToString()
      };
      entity["Name"] = item.Name;
      entity["Description"] = item.Description;
      entity["Deadline"] = item.Deadline?.UtcDateTime;
      entity["CreatedAt"] = item.CreatedAt.UtcDateTime;
      entity["UpdatedAt"] = item.UpdatedAt?.UtcDateTime;
      return entity;
    }

    private TaskItem FromEntity(TableEntity e)
    {
      return new TaskItem
      {
        Id = int.Parse(e.RowKey),
        Name = e.GetString("Name") ?? "",
        Description = e.GetString("Description") ?? "",
        Deadline = e.ContainsKey("Deadline") && e["Deadline"] != null ? DateTime.SpecifyKind(Convert.ToDateTime(e["Deadline"]), DateTimeKind.Utc) : (DateTimeOffset?)null,
        CreatedAt = e.ContainsKey("CreatedAt") ? DateTime.SpecifyKind(Convert.ToDateTime(e["CreatedAt"]), DateTimeKind.Utc) : DateTimeOffset.UtcNow,
        UpdatedAt = e.ContainsKey("UpdatedAt") && e["UpdatedAt"] != null ? DateTime.SpecifyKind(Convert.ToDateTime(e["UpdatedAt"]), DateTimeKind.Utc) : (DateTimeOffset?)null
      };
    }

    public async Task<TaskItem> CreateAsync(TaskItem item)
    {
      item.CreatedAt = DateTimeOffset.UtcNow;
      var entity = ToEntity(item);
      await _table.AddEntityAsync(entity);
      return item;
    }

    public async Task<bool> DeleteAsync(int id)
    {
      // PartitionKey unknown; we'll query the entity first
      var q = _table.QueryAsync<TableEntity>(filter: $"RowKey eq '{id}'");
      await foreach (var e in q)
      {
        await _table.DeleteEntityAsync(e.PartitionKey, e.RowKey);
        return true;
      }
      return false;
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync()
    {
      var results = new List<TaskItem>();
      await foreach (var e in _table.QueryAsync<TableEntity>())
      {
        results.Add(FromEntity(e));
      }
      return results;
    }

    public async Task<TaskItem?> GetByIdAsync(int id)
    {
      var q = _table.QueryAsync<TableEntity>(filter: $"RowKey eq '{id}'");
      await foreach (var e in q)
      {
        return FromEntity(e);
      }
      return null;
    }

    public async Task<TaskItem?> UpdateAsync(TaskItem item)
    {
      // find existing entity
      var existing = await GetByIdAsync(item.Id);
      if (existing == null) return null;
      item.UpdatedAt = DateTimeOffset.UtcNow;
      var entity = ToEntity(item);
      await _table.UpsertEntityAsync(entity, TableUpdateMode.Replace);
      return item;
    }

    public async Task<TaskItem?> AddImageAsync(int taskId, string imageUrl)
    {
      var task = await GetByIdAsync(taskId);
      if (task == null) return null;

      task.ImageUrls.Add(imageUrl);
      task.UpdatedAt = DateTimeOffset.UtcNow;

      var entity = ToEntity(task);
      await _table.UpsertEntityAsync(entity, TableUpdateMode.Replace);
      return task;
    }


  }
}
