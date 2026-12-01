using System;
using System.Collections.Generic;
using System.Linq;
using Dapper;
using Microsoft.Data.Sqlite;

class TodoItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool IsCompleted { get; set; }
}

class TodoRepository
{
    private string connectionString = "Data Source=tasks.db";

    public void InitDatabase()
    {
        using var db = new SqliteConnection(connectionString);

        db.Execute(@"
            CREATE TABLE IF NOT EXISTS TodoItems (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                IsCompleted INTEGER NOT NULL DEFAULT 0
            );
        ");
    }

    public int Add(string title)
    {
        using var db = new SqliteConnection(connectionString);

        return db.Execute(
            "INSERT INTO TodoItems (Title, IsCompleted) VALUES (@Title, 0)",
            new { Title = title });
    }

    public List<TodoItem> GetAll()
    {
        using var db = new SqliteConnection(connectionString);

        return db.Query<TodoItem>(
            "SELECT * FROM TodoItems ORDER BY Id").ToList();
    }

    public TodoItem? GetById(int id)
    {
        using var db = new SqliteConnection(connectionString);

        return db.QueryFirstOrDefault<TodoItem>(
            "SELECT * FROM TodoItems WHERE Id = @Id",
            new { Id = id });
    }

    public int MarkCompleted(int id)
    {
        using var db = new SqliteConnection(connectionString);

        return db.Execute(
            "UPDATE TodoItems SET IsCompleted = 1 WHERE Id = @Id",
            new { Id = id });
    }

    public int Delete(int id)
    {
        using var db = new SqliteConnection(connectionString);

        return db.Execute(
            "DELETE FROM TodoItems WHERE Id = @Id",
            new { Id = id });
    }
}

class Program
{
    static void Main()
    {
        TodoRepository repository = new TodoRepository();

        repository.InitDatabase();

        repository.Add("Сделать домашнее задание");
        repository.Add("Купить продукты");
        repository.Add("Подготовиться к зачету");

        Console.WriteLine("Все задачи:");

        List<TodoItem> tasks = repository.GetAll();
        PrintTasks(tasks);

        int id = tasks[0].Id;
        repository.MarkCompleted(id);

        Console.WriteLine("\nПоиск существующей задачи:");

        TodoItem? task = repository.GetById(id);

        if (task != null)
        {
            Console.WriteLine(
                $"{task.Id}. {task.Title} | Выполнена: {task.IsCompleted}");
        }

        Console.WriteLine("\nПоиск несуществующей задачи:");

        TodoItem? missingTask = repository.GetById(-1);

        if (missingTask == null)
        {
            Console.WriteLine("Задача не найдена (null)");
        }

        repository.Delete(tasks[1].Id);

        Console.WriteLine("\nСписок после удаления:");
        PrintTasks(repository.GetAll());
    }

    static void PrintTasks(List<TodoItem> tasks)
    {
        foreach (TodoItem task in tasks)
        {
            Console.WriteLine(
                $"{task.Id}. {task.Title} | Выполнена: {task.IsCompleted}");
        }
    }
}
