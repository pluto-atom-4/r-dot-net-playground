namespace RNetApp.Core.Interfaces;

/// <summary>
/// Contract for parsing ATLAS data files.
/// </summary>
public interface IParser
{
    /// <summary>
    /// Parses an ATLAS data file and returns cleaned data.
    /// </summary>
    /// <param name="filePath">Path to the ATLAS file</param>
    /// <returns>Parsed data ready for R processing</returns>
    Task<object> ParseAsync(string filePath);
}
