using System.Text.Json;
using TodoApi.Models;

namespace TodoApi.Services;

public class TodoService
{
    private readonly string _dataPath;
    private readonly List<TodoItem> _todos;

    public TodoService(string dataPath)
    {
        _dataPath = dataPath;
        _todos = LoadTodos();
    }

    public List<TodoItem> GetAll() => _todos;

    public TodoItem? GetById(int id) => _todos.FirstOrDefault(t => t.Id == id);

    public TodoItem Add(TodoItem newTodo)
    {
        int nextId = _todos.Count == 0 ? 1 : _todos.Max(t => t.Id) + 1;
        newTodo.Id = nextId;
        newTodo.CreatedAt = DateTime.Now;
        _todos.Add(newTodo);
        SaveTodos();
        return newTodo;
    }

    public TodoItem? Update(int id, TodoItem updated)
    {
        var todo = _todos.FirstOrDefault(t => t.Id == id);
        if (todo == null) return null;

        todo.Title = updated.Title ?? todo.Title;
        todo.Notes = updated.Notes ?? todo.Notes;
        todo.IsDone = updated.IsDone;
        SaveTodos();
        return todo;
    }

    public bool Delete(int id)
    {
        var todo = _todos.FirstOrDefault(t => t.Id == id);
        if (todo == null) return false;

        _todos.Remove(todo);
        SaveTodos();
        return true;
    }

    public int ClearCompleted()
    {
        int removed = _todos.RemoveAll(t => t.IsDone);
        if (removed > 0) SaveTodos();
        return removed;
    }

    // ---------------- Private helpers ----------------
    private List<TodoItem> LoadTodos()
    {
        if (!File.Exists(_dataPath)) return new List<TodoItem>();
        var json = File.ReadAllText(_dataPath);
        return string.IsNullOrWhiteSpace(json)
            ? new List<TodoItem>()
            : JsonSerializer.Deserialize<List<TodoItem>>(json) ?? new List<TodoItem>();
    }

    private void SaveTodos()
    {
        var opts = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(_todos, opts);
        File.WriteAllText(_dataPath, json);
    }
}