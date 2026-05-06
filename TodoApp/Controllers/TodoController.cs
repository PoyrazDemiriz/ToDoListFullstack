using Microsoft.AspNetCore.Mvc;
using TodoApp.Models;

namespace TodoApp.Controllers;

public class TodoController : Controller
{
    // We use a static list because this project intentionally has no database.
    // Static keeps the data in memory while the application is running.
    // Important: tasks reset when the app restarts.
    private static readonly List<TodoItem> Tasks = new();

    // Simple counter to generate unique IDs for new tasks.
    private static int _nextId = 1;

    /// <summary>
    /// Shows all tasks on the main page.
    /// </summary>
    [HttpGet]
    public IActionResult Index()
    {
        return View(Tasks);
    }

    /// <summary>
    /// Adds a new task when user submits the form.
    /// Prevents empty or whitespace-only titles.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(string title)
    {
        // Validate user input so empty tasks are not added.
        if (string.IsNullOrWhiteSpace(title))
        {
            TempData["ErrorMessage"] = "Please enter a task title before adding.";
            return RedirectToAction(nameof(Index));
        }

        // Create and store the new task in the in-memory list.
        Tasks.Add(new TodoItem
        {
            Id = _nextId++,
            Title = title.Trim(),
            IsCompleted = false
        });

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Deletes one task by its ID.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        // Find the task to remove.
        var task = Tasks.FirstOrDefault(t => t.Id == id);

        // Remove only if found to avoid errors.
        if (task is not null)
        {
            Tasks.Remove(task);
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Switches completion state (completed <-> pending) for one task.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Toggle(int id)
    {
        // Find the task to toggle.
        var task = Tasks.FirstOrDefault(t => t.Id == id);

        // Flip the status only if the task exists.
        if (task is not null)
        {
            task.IsCompleted = !task.IsCompleted;
        }

        return RedirectToAction(nameof(Index));
    }
}
