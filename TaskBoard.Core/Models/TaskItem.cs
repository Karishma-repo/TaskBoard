namespace TaskBoard.Core.Models
{
  public class TaskItem
  {
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTimeOffset? Deadline { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; }
    public List<string> ImageUrls { get; set; } = new();
    public bool IsFavorite { get; set; } = false;
  }
}
