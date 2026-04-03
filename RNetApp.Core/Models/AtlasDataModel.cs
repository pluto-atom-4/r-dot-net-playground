namespace RNetApp.Core.Models;

/// <summary>
/// Represents parsed ATLAS data ready for R processing.
/// </summary>
public class AtlasDataModel
{
    /// <summary>
    /// Unique identifier for this dataset.
    /// </summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Name or description of the dataset.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Raw data content.
    /// </summary>
    public Dictionary<string, object> Data { get; set; } = new();

    /// <summary>
    /// Metadata about the data (source file, parsing date, etc).
    /// </summary>
    public Dictionary<string, string> Metadata { get; set; } = new();

    /// <summary>
    /// Indicates whether this data has been validated and is safe to process.
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// Validation errors, if any.
    /// </summary>
    public List<string> ValidationErrors { get; set; } = new();
}
