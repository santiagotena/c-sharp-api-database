using System.IO;
using TodoApi.Models;
using TodoApi.Services;
using Xunit;
using FluentAssertions;

namespace TodoApi.Tests;

public class TodoServiceTests
{
    private string GetTempFilePath() => Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.json");

    [Fact]
    public void Add_ShouldAddTodo()
    {
        var path = GetTempFilePath();
        var service = new TodoService(path);

        var todo = new TodoItem { Title = "Test Todo" };
        var added = service.Add(todo);

        added.Id.Should().Be(1);
        added.Title.Should().Be("Test Todo");

        var all = service.GetAll();
        all.Should().ContainSingle();
    }

    [Fact]
    public void Update_ShouldModifyTodo()
    {
        var path = GetTempFilePath();
        var service = new TodoService(path);
        var todo = service.Add(new TodoItem { Title = "Old Title" });

        var updated = new TodoItem { Title = "New Title", IsDone = true };
        var result = service.Update(todo.Id, updated);

        result.Should().NotBeNull();
        result!.Title.Should().Be("New Title");
        result.IsDone.Should().BeTrue();
    }

    [Fact]
    public void Delete_ShouldRemoveTodo()
    {
        var path = GetTempFilePath();
        var service = new TodoService(path);
        var todo = service.Add(new TodoItem { Title = "To Delete" });

        var success = service.Delete(todo.Id);
        success.Should().BeTrue();
        service.GetAll().Should().BeEmpty();
    }

    [Fact]
    public void ClearCompleted_ShouldRemoveOnlyCompletedTodos()
    {
        var path = GetTempFilePath();
        var service = new TodoService(path);

        service.Add(new TodoItem { Title = "Todo 1", IsDone = true });
        service.Add(new TodoItem { Title = "Todo 2", IsDone = false });

        var removed = service.ClearCompleted();

        removed.Should().Be(1);
        var all = service.GetAll();
        all.Should().HaveCount(1);
        all[0].Title.Should().Be("Todo 2");
    }

    [Fact]
    public void GetById_ShouldReturnCorrectTodo()
    {
        var path = GetTempFilePath();
        var service = new TodoService(path);

        var todo = service.Add(new TodoItem { Title = "Find Me" });
        var fetched = service.GetById(todo.Id);

        fetched.Should().NotBeNull();
        fetched!.Title.Should().Be("Find Me");
    }
}