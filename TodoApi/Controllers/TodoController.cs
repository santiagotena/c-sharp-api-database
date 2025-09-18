using Microsoft.EntityFrameworkCore;
using TodoApi.Models;
using TodoApi.Data;

namespace TodoApi.Controllers;

public static class TodoEndpoints
{
    public static void MapTodoEndpoints(this WebApplication app)
    {
        // Get all
        app.MapGet("/todos", async (TodoDbContext db) =>
            await db.Todos.ToListAsync());

        // Get by id
        app.MapGet("/todos/{id:int}", async (int id, TodoDbContext db) =>
            await db.Todos.FindAsync(id) is TodoItem todo
                ? Results.Ok(todo)
                : Results.NotFound());

        // Create
        app.MapPost("/todos", async (TodoItem newTodo, TodoDbContext db) =>
        {
            db.Todos.Add(newTodo);
            await db.SaveChangesAsync();
            return Results.Created($"/todos/{newTodo.Id}", newTodo);
        });

        // Update
        app.MapPut("/todos/{id:int}", async (int id, TodoItem updated, TodoDbContext db) =>
        {
            var todo = await db.Todos.FindAsync(id);
            if (todo is null) return Results.NotFound();

            todo.Title = updated.Title ?? todo.Title;
            todo.Notes = updated.Notes ?? todo.Notes;
            todo.IsDone = updated.IsDone;
            await db.SaveChangesAsync();

            return Results.Ok(todo);
        });

        // Delete
        app.MapDelete("/todos/{id:int}", async (int id, TodoDbContext db) =>
        {
            var todo = await db.Todos.FindAsync(id);
            if (todo is null) return Results.NotFound();

            db.Todos.Remove(todo);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        // Clear completed
        app.MapDelete("/todos/clear-completed", async (TodoDbContext db) =>
        {
            var completed = await db.Todos.Where(t => t.IsDone).ToListAsync();
            db.Todos.RemoveRange(completed);
            var removed = await db.SaveChangesAsync();
            return Results.Ok(new { removed });
        });
    }
}