# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a .NET 8 desktop application (WPF/WinUI 3) that bridges modern C# with R-based ATLAS data processing algorithms. The application follows a **Hexagonal/Onion Architecture** to keep R-processing logic decoupled from UI concerns.

## Architecture

The solution uses a layered, decoupled design with four primary layers:

### UI Layer (`RNetApp.UI`)
- **Framework**: WPF or WinUI 3 (WPF preferred if third-party controls are needed; WinUI 3 for modern Windows 11 styling)
- **Pattern**: MVVM using CommunityToolkit.Mvvm for testability
- **Responsibility**: User interactions, data visualization, navigation

### Core Layer (`RNetApp.Core`)
- **Responsibility**: Domain models, business logic interfaces, data contracts
- **Key Components**:
  - `IParser`: Contract for parsing ATLAS data files
  - `IModelRunner`: Contract for executing R models
  - `Models/`: Data schemas representing parsed ATLAS data

### Infrastructure Layer (`RNetApp.Infrastructure`)
- **Responsibility**: Implementation of parsing, file I/O, and R integration
- **Key Components**:
  - `RInterop/`: R.NET integration (in-process R engine) or ProcessStartInfo wrapper (external Rscript.exe)
  - `FileSystem/`: ATLAS file parsing and data cleaning (C# handles messy file I/O before passing to R)

### Resources (`RNetApp.Resources`)
- Contains cloned R scripts from Columbia-Basin-Research-West/cbrATLAS repository
- R.NET or process-based wrapper calls these scripts with cleaned data

## Data Flow

1. **Ingest & Parse**: C# parses raw ATLAS files, cleans data
2. **Process**: Clean data passed to R scripts (via R.NET or external process)
3. **Visualize**: Results displayed via native controls (ScottPlot, LiveCharts2) or WebView2 (for Plotly/Shiny outputs)

## R Integration Strategy

**Chosen: Option A (R.NET In-Process)**
- Hosts R engine inside the .NET app for performance
- Requires R to be installed on client machines
- Data exchange faster than process wrappers
- Memory management must be handled carefully

## Technology Stack

| Component | Technology |
|-----------|-----------|
| Framework | .NET 8 (LTS) |
| UI Framework | WPF or WinUI 3 |
| MVVM | CommunityToolkit.Mvvm |
| R Integration | R.NET (primary) or R CLI wrapper |
| Data Exchange | CsvHelper, JSON |
| Charting (Native) | ScottPlot or LiveCharts2 |
| Web Visualization | WebView2 + Plotly/Leaflet |

## Development Commands

### Build
```bash
dotnet build
```

### Run
```bash
dotnet run --project RNetApp.UI
```

### Test
```bash
dotnet test
```

### Run Single Test
```bash
dotnet test --filter "ClassName.TestMethodName"
```

### Clean
```bash
dotnet clean
```

### Format/Lint
```bash
dotnet format
```

## Project Structure

```
RNetApp.Solution/
├── RNetApp.UI/                 # WPF/WinUI 3 desktop app
│   ├── ViewModels/           # MVVM view models
│   ├── Views/                # XAML UI definitions
│   └── Resources/            # Themes, icons
├── RNetApp.Core/               # Core domain logic
│   ├── Interfaces/           # IParser, IModelRunner, etc.
│   └── Models/               # Data contracts
├── RNetApp.Infrastructure/     # Implementation details
│   ├── RInterop/             # R.NET or CLI wrapper
│   └── FileSystem/           # ATLAS file parsing
├── RNetApp.Resources/          # Static R scripts
│   └── R_Scripts/            # Columbia-Basin-Research-West algorithms
└── RNetApp.Tests/              # Unit tests
```

## Key Design Principles

1. **Separation of Concerns**: UI, domain logic, and infrastructure are in separate projects
2. **Dependency Inversion**: Depend on interfaces (IParser, IModelRunner), not concrete implementations
3. **MVVM for Testability**: Logic in ViewModels, not code-behind
4. **Data Cleaning in C#**: Validate and clean ATLAS data before passing to R to minimize R-side errors
5. **R as a Blackbox**: Treat R scripts as external processes with known contracts

## Common Workflows

### Adding a New R Script
1. Place the R script in `RNetApp.Resources/R_Scripts/`
2. Create an interface in `RNetApp.Core/Interfaces/` (e.g., `IMyRModel`)
3. Implement in `RNetApp.Infrastructure/RInterop/` with a wrapper that calls the R script
4. Wire up in `RNetApp.UI` via dependency injection

### Parsing a New ATLAS File Format
1. Add parsing logic to `RNetApp.Infrastructure/FileSystem/`
2. Define the data model in `RNetApp.Core/Models/`
3. Implement `IParser` if it's a new parser type
4. Test with sample files before integration

### Visualization
- **Native/Fast**: Use ScottPlot or LiveCharts2 directly in XAML
- **Complex/Interactive**: Generate Plotly JSON in R, display via WebView2

## Testing Strategy

- Unit tests for Core models and business logic
- Integration tests for FileSystem parsing and R integration
- UI tests via MVVM testing (ViewModel unit tests cover logic)
- Use CsvHelper test data fixtures for file parsing tests

## Dependency Injection

Use Microsoft.Extensions.DependencyInjection or manual wiring in the WPF App.xaml.cs. Example:
```csharp
var services = new ServiceCollection();
services.AddScoped<IParser, AtlasFileParser>();
services.AddScoped<IModelRunner, RNetModelRunner>();
// etc.
```

## Performance Considerations

- R.NET memory: Release R objects explicitly after use (`engine.Dispose()`)
- File I/O: Stream large ATLAS files instead of loading into memory
- Async/await: Keep UI responsive during R processing and file parsing
- Data transfer: Minimize data size passed between C# and R (pre-filter, aggregate)

## Resources

- Columbia-Basin-Research-West/cbrATLAS: https://github.com/Columbia-Basin-Research-West/cbrATLAS
- R.NET Documentation: https://rdotnet.fandom.com/wiki/R.NET_Documentation
- CommunityToolkit.Mvvm: https://github.com/CommunityToolkit/dotnet
