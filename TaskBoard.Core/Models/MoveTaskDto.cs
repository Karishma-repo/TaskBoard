namespace TaskBoard.Core.Models
{
  public class MoveTaskDto
  {
    public int TaskId { get; set; }
    public int FromColumnId { get; set; }
    public int ToColumnId { get; set; }
  }
}
