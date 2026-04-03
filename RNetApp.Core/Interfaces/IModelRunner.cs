namespace RNetApp.Core.Interfaces;

/// <summary>
/// Contract for executing R models/scripts.
/// </summary>
public interface IModelRunner
{
    /// <summary>
    /// Runs an R model/script with the provided input data.
    /// </summary>
    /// <param name="scriptName">Name of the R script to run</param>
    /// <param name="inputData">Cleaned input data from the parser</param>
    /// <returns>Model results/output</returns>
    Task<object> RunModelAsync(string scriptName, object inputData);
}
