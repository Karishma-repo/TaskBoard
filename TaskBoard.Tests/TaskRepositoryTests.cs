using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaskBoard.Core.Models;
using TaskBoard.Core.Repositories;
using TaskBoard.Infrastructure.Repositories;

namespace TaskBoard.Tests
{
  public class TaskRepositoryTests
  {
    private ITaskRepository _repo = null!;
    private InMemoryTaskBoardRepository _boardRepo = null!;

    [SetUp]
    public void Setup()
    {
      _repo = new InMemoryTaskRepository();
      _boardRepo = new InMemoryTaskBoardRepository();
    }

    [Test]
    public async Task CreateTask_ShouldSucceed()
    {
      var t = new TaskItem { Name = "Test task", Description = "desc", Deadline = DateTimeOffset.UtcNow.AddDays(1) };
      var created = await _repo.CreateAsync(t);
      Assert.IsNotNull(created);
      Assert.AreEqual("Test task", created.Name);

      var fetched = await _repo.GetByIdAsync(created.Id);
      Assert.IsNotNull(fetched);
    }

    [Test]
    public async Task EditTask_ShouldPersistChanges()
    {
      var t = new TaskItem { Name = "Original", Description = "d" };
      var created = await _repo.CreateAsync(t);

      created.Name = "Updated";
      created.Description = "NewDesc";

      var updated = await _repo.UpdateAsync(created);
      Assert.IsNotNull(updated);
      Assert.AreEqual("Updated", updated!.Name);

      var fetched = await _repo.GetByIdAsync(created.Id);
      Assert.IsNotNull(fetched);
      Assert.AreEqual("NewDesc", fetched!.Description);
    }

    [Test]
    public async Task DeleteTask_ShouldRemove()
    {
      var t = new TaskItem { Name = "WillDelete" };
      var created = await _repo.CreateAsync(t);

      var deleted = await _repo.DeleteAsync(created.Id);
      Assert.IsTrue(deleted);

      var fetched = await _repo.GetByIdAsync(created.Id);
      Assert.IsNull(fetched);
    }

    [Test]
    public async Task AttachImage_ShouldAddImageToTask()
    {
      var task = new TaskItem { Name = "Image Test" };
      var created = await _repo.CreateAsync(task);

      var imageUrl = "https://example.com/image.png";
      var updated = await _repo.AddImageAsync(created.Id, imageUrl);

      Assert.IsNotNull(updated);
      Assert.Contains(imageUrl, updated!.ImageUrls);
    }

    [Test]
    public async Task DrillIntoTask_ShouldReturnFullTaskDetails()
    {
      var task = new TaskItem
      {
        Name = "Drill Test",
        Description = "Full details test",
        Deadline = DateTimeOffset.UtcNow.AddDays(2),
        ImageUrls = new List<string> { "https://example.com/image.png" }
      };
      var created = await _repo.CreateAsync(task);
      var fetched = await _repo.GetByIdAsync(created.Id);

      // Assert
      Assert.IsNotNull(fetched);
      Assert.AreEqual(created.Id, fetched!.Id);
      Assert.AreEqual("Drill Test", fetched.Name);
      Assert.AreEqual("Full details test", fetched.Description);
      Assert.AreEqual(created.Deadline, fetched.Deadline);
      Assert.AreEqual(1, fetched.ImageUrls.Count);
      Assert.AreEqual("https://example.com/image.png", fetched.ImageUrls[0]);
    }

    [Test]
    public async Task TasksInColumn_ShouldBeSorted_FavoritesFirstThenAlphabetical()
    {
      // Arrange
      var column = await _boardRepo.AddColumnAsync("ToDo");

      var t1 = await _boardRepo.AddTaskToColumnAsync(column.Id, new TaskItem { Name = "Beta" });
      var t2 = await _boardRepo.AddTaskToColumnAsync(column.Id, new TaskItem { Name = "Alpha", IsFavorite = true });
      var t3 = await _boardRepo.AddTaskToColumnAsync(column.Id, new TaskItem { Name = "Gamma" });

      // Act
      var sorted = _boardRepo.GetSortedTasksInColumn(column.Id).ToList();

      // Assert
      Assert.AreEqual(3, sorted.Count);
      Assert.IsTrue(sorted[0].IsFavorite);             // Favorite first
      Assert.AreEqual("Alpha", sorted[0].Name);        // Favorite "Alpha" at top
      Assert.AreEqual("Beta", sorted[1].Name);         // Then alphabetical
      Assert.AreEqual("Gamma", sorted[2].Name);
    }

  }
}
