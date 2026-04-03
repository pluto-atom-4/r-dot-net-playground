# Copilot Instructions for RNetApp

This guide helps Copilot sessions work effectively with the RNetApp .NET 8 desktop application. See `CLAUDE.md` and `docs/start-from.here.md` for detailed architecture context.

## Build, Test & Lint Commands

### Build
```bash
dotnet build
```

### Run the Application
```bash
dotnet run --project RNetApp.UI
```

### Run All Tests
```bash
dotnet test
```

### Run a Single Test
```bash
dotnet test --filter "ClassName.TestMethodName"
```

### Run Tests with Verbose Output
```bash
dotnet test --verbosity detailed
```

### Format Code
```bash
dotnet format
```

### Clean Build
```bash
dotnet clean
```

## Architecture Overview

### Hexagonal (Onion) Architecture
The solution follows a 4-layer architecture to keep R-processing logic decoupled from UI concerns:

| Layer | Project | Responsibility |
|-------|---------|-----------------|
| **UI** | RNetApp.UI | WPF desktop app, MVVM pattern, user interactions |
| **Core** | RNetApp.Core | Domain models, interfaces (IParser, IModelRunner), data contracts |
| **Infrastructure** | RNetApp.Infrastructure | Implementations: file parsing, R integration, I/O |
| **Resources** | RNetApp.Resources | Static R scripts from Columbia-Basin-Research-West/cbrATLAS |

### Data Flow
1. **Parse**: C# reads raw ATLAS files, validates and cleans data
2. **Process**: Clean data passed to R scripts (via R.NET in-process)
3. **Visualize**: Results displayed via ScottPlot, LiveCharts2, or WebView2 (Plotly)

### Key Interfaces
- **IParser**: Contract for parsing ATLAS data files (returns cleaned data)
- **IModelRunner**: Contract for executing R models

## Key Conventions

### Namespace Structure
- Use full namespace paths: `namespace RNetApp.Core.Models;` (file-scoped namespaces)
- Match folder hierarchy to namespace hierarchy

### Code Style & Language Features
- **Target**: .NET 8, C# latest
- **Implicit Usings**: Enabled (no redundant `using` statements for common namespaces)
- **Nullable Reference Types**: Enabled (use `?` to indicate nullable references)
- **XML Documentation**: Required for public types and members
  ```csharp
  /// <summary>
  /// Represents parsed ATLAS data ready for R processing.
  /// </summary>
  public class AtlasDataModel { }
  ```

### MVVM Pattern (UI Layer)
- Use `CommunityToolkit.Mvvm` for ViewModels
- Logic belongs in ViewModels, **not** code-behind
- Keep Views (XAML) thin — only UI binding and layout

### Dependency Injection
- Configure in `App.xaml.cs` using `Microsoft.Extensions.DependencyInjection`
- Register interfaces with their implementations:
  ```csharp
  services.AddSingleton<IParser, AtlasFileParser>();
  services.AddSingleton<IModelRunner, RNetModelRunner>();
  ```
- Access via `App.Current.Services.GetRequiredService<T>()`

### Testing
- **Framework**: xUnit
- **Mocking**: Moq
- **Structure**: Organize tests by layer (CoreTests, InfrastructureTests, UITests)
- **Pattern**: Arrange-Act-Assert
  ```csharp
  [Fact]
  public void Method_ShouldBehavior_WhenCondition()
  {
      // Arrange
      var obj = new MyClass();
      
      // Act
      var result = obj.DoSomething();
      
      // Assert
      Assert.True(result);
  }
  ```

### R Integration
- Use R.NET for in-process R execution
- **Important**: Explicitly dispose R objects to prevent memory leaks
- Pass cleaned C# data to R scripts; validate data in C# before sending
- Treat R scripts as blackbox processors with known input/output contracts

### File Parsing
- Place parsing logic in `RNetApp.Infrastructure/FileSystem/`
- Define data models in `RNetApp.Core/Models/`
- Handle large files via streaming, not full load-to-memory
- Validate and clean data before passing to R

## Common Workflows

### Adding a New R Script
1. Place R script in `RNetApp.Resources/R_Scripts/`
2. Create interface in `RNetApp.Core/Interfaces/` (e.g., `IMyModel`)
3. Implement wrapper in `RNetApp.Infrastructure/RInterop/`
4. Register in `App.xaml.cs` DI container
5. Use in ViewModels or services

### Adding a New ATLAS File Format Parser
1. Implement `IParser` or create new interface in `RNetApp.Core/Interfaces/`
2. Add parser logic to `RNetApp.Infrastructure/FileSystem/`
3. Define data model in `RNetApp.Core/Models/`
4. Register in DI container
5. Add integration tests with sample files

### UI Visualization
- **Simple/Native**: Use ScottPlot or LiveCharts2 directly in XAML for performance
- **Complex/Interactive**: Generate Plotly JSON in R, display via WebView2

## Tech Stack

| Component | Technology |
|-----------|-----------|
| Framework | .NET 8 (LTS) |
| UI | WPF |
| MVVM Toolkit | CommunityToolkit.Mvvm 8.3.2+ |
| Testing | xUnit 2.7.0+, Moq 4.20.70+ |
| R Integration | R.NET (in-process) |
| Data Format | CSV (CsvHelper), JSON |
| Charting | ScottPlot or LiveCharts2 |
| Web Visualization | WebView2 + Plotly/Leaflet |

## Performance Considerations

- **R.NET Memory**: Release R objects explicitly after use; avoid memory leaks
- **File I/O**: Stream large ATLAS files instead of loading entirely into memory
- **Async/Await**: Use async methods in Infrastructure layer to keep UI responsive
- **Data Transfer**: Minimize data size between C# and R (pre-filter, aggregate in C#)

## Testing Tips

- Test Core models and business logic with unit tests
- Use integration tests for file parsing and R integration
- Mock external dependencies (R engine, file system) in unit tests
- Use xUnit `Fact` for single test cases, `Theory` + `InlineData` for parameterized tests

## Recommended MCP Servers

Configure these in your Copilot IDE settings for enhanced productivity:

- **Filesystem MCP**: Efficient codebase exploration and file operations
- **Debugging MCP**: Inspect R.NET runtime state and WPF component hierarchies during development

## Useful Resources

- Columbia-Basin-Research-West/cbrATLAS: https://github.com/Columbia-Basin-Research-West/cbrATLAS
- R.NET Documentation: https://rdotnet.fandom.com/wiki/R.NET_Documentation
- CommunityToolkit.Mvvm: https://github.com/CommunityToolkit/dotnet
- xUnit: https://xunit.net/
