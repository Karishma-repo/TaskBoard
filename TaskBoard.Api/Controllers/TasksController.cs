using Microsoft.AspNetCore.Mvc;
using TaskBoard.Core.Models;
using TaskBoard.Core.Repositories;
using TaskBoard.Infrastructure.Repositories;

namespace TaskBoard.Api.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class TasksController : ControllerBase
  {
    private readonly ITaskRepository _repo;
    private readonly InMemoryTaskBoardRepository _boardRepo;
    public TasksController(ITaskRepository repo, InMemoryTaskBoardRepository boardRepo)
    {
      _repo = repo;
      _boardRepo = boardRepo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
      var t = await _repo.GetByIdAsync(id);
      return t == null ? NotFound() : Ok(t);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TaskItem dto)
    {
      if (string.IsNullOrWhiteSpace(dto.Name)) return BadRequest("Name required");
      var created = await _repo.CreateAsync(dto);
      return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] TaskItem dto)
    {
      var existing = await _repo.GetByIdAsync(id);
      if (existing == null) return NotFound();
      // copy editable fields
      existing.Name = dto.Name;
      existing.Description = dto.Description;
      existing.Deadline = dto.Deadline;
      var updated = await _repo.UpdateAsync(existing);
      return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
      var ok = await _repo.DeleteAsync(id);
      if (!ok) return NotFound();
      return NoContent();
    }

    [HttpPost("{id:int}/images")]
    public async Task<IActionResult> AttachImage(int id, [FromBody] string imageUrl)
    {
      if (string.IsNullOrWhiteSpace(imageUrl)) return BadRequest("Image URL required");

      var updated = await _repo.AddImageAsync(id, imageUrl);
      return updated == null ? NotFound() : Ok(updated);
    }

    [HttpPost("columns")]
    public async Task<IActionResult> CreateColumn([FromBody] string columnName)
    {
      if (string.IsNullOrWhiteSpace(columnName)) return BadRequest("Column name required");

      var column = await _boardRepo.AddColumnAsync(columnName);
      return Ok(column);
    }

    [HttpGet("columns")]
    public async Task<IActionResult> GetColumns()
    {
      var columns = await _boardRepo.GetAllColumnsAsync();
      return Ok(columns);
    }

    [HttpPost("columns/move")]
    public async Task<IActionResult> MoveTask([FromBody] MoveTaskDto dto)
    {
      var success = await _boardRepo.MoveTaskAsync(dto.TaskId, dto.FromColumnId, dto.ToColumnId);
      return success ? Ok() : NotFound("Task or column not found");
    }

    [HttpGet("columns/{columnId:int}/tasks/sorted")]
    public IActionResult GetSortedTasks(int columnId)
    {
      var tasks = _boardRepo.GetSortedTasksInColumn(columnId);
      return Ok(tasks);
    }
  }
}
