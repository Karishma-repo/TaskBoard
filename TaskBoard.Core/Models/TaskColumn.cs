namespace TaskBoard.Core.Models
{
  public class TaskColumn
  {
    public int Id { get; set; } // auto-increment
    public string Name { get; set; } = string.Empty; // e.g., "ToDo", "In Progress", "Done"
    public List<TaskItem> Tasks { get; set; } = new();
  }

}
