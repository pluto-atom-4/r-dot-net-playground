namespace RNetApp.Core.Models;

/// <summary>
/// Represents the output from an R model execution.
/// </summary>
public class ModelResult
{
    /// <summary>
    /// The model script that was executed.
    /// </summary>
    public string ModelName { get; set; } = string.Empty;

    /// <summary>
    /// Timestamp when the model was executed.
    /// </summary>
    public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// The processed results from R.
    /// </summary>
    public object? ResultData { get; set; }

    /// <summary>
    /// Whether the model execution was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Error message if execution failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Execution time in milliseconds.
    /// </summary>
    public long ExecutionTimeMs { get; set; }
}
