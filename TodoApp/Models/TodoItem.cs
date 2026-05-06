namespace TodoApp.Models;

/// <summary>
/// Represents one to-do task in the app.
/// </summary>
public class TodoItem
{
    /// <summary>
    /// Unique identifier for each task.
    /// We use this value to find, toggle, and delete a specific item.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The text/title that the user types for a task.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// True means the task is completed, false means it is still pending.
    /// </summary>
    public bool IsCompleted { get; set; }
}
