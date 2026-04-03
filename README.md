# RNetApp

A modern .NET 8 desktop application that bridges C# with R-based ATLAS data processing algorithms. RNetApp ingests raw ATLAS data, cleanses it in C#, processes it through R algorithms, and visualizes results in a responsive WPF interface.

## Features

- **Data Ingestion & Parsing**: Robust C# parsing of ATLAS file formats with validation and data cleaning
- **R Integration**: In-process R execution via R.NET for high-performance algorithm execution
- **Modular Architecture**: Hexagonal/Onion architecture separating concerns across UI, Core, Infrastructure, and Resources layers
- **Interactive Visualization**: Native charting with ScottPlot/LiveCharts2 or web-based visualization via WebView2 + Plotly
- **Type-Safe MVVM**: MVVM pattern using CommunityToolkit.Mvvm for maintainable, testable UI logic
- **Extensible Design**: Easy to add new parsers, R scripts, and visualization types

## Quick Start

### Prerequisites

- **.NET 8 SDK** or later ([download](https://dotnet.microsoft.com/download))
- **R** installed on your system (for R.NET in-process integration) ([download](https://www.r-project.org/))
- **Visual Studio 2022** (Community or higher) or **JetBrains Rider**

### Build & Run

```bash
# Clone the repository
git clone <repository-url>
cd r-dot-net-playground

# Build the solution
dotnet build

# Run the application
dotnet run --project RNetApp.UI
```

### Run Tests

```bash
# Run all tests
dotnet test

# Run a specific test
dotnet test --filter "AtlasDataModelTests.AtlasDataModel_ShouldCreateWithDefaults"

# Run with verbose output
dotnet test --verbosity detailed
```

### Format Code

```bash
dotnet format
```

## Project Structure

```
RNetApp.Solution/
├── RNetApp.UI/                    # WPF desktop application
│   ├── ViewModels/                # MVVM ViewModels using CommunityToolkit.Mvvm
│   ├── Views/                     # XAML UI definitions
│   ├── Resources/                 # Themes, styles, icons
│   ├── App.xaml.cs                # Dependency injection configuration
│   └── MainWindow.xaml.cs         # Main application window
│
├── RNetApp.Core/                  # Domain layer (no dependencies on UI or Infrastructure)
│   ├── Interfaces/
│   │   ├── IParser.cs             # Contract for ATLAS file parsing
│   │   └── IModelRunner.cs        # Contract for R model execution
│   └── Models/
│       ├── AtlasDataModel.cs      # Parsed ATLAS data representation
│       └── ModelResult.cs         # R model execution results
│
├── RNetApp.Infrastructure/        # Implementation details
│   ├── FileSystem/
│   │   └── AtlasFileParser.cs     # ATLAS file parsing implementation
│   └── RInterop/
│       └── RNetModelRunner.cs     # R.NET wrapper for R execution
│
├── RNetApp.Resources/             # Static resources
│   └── R_Scripts/                 # R scripts from Columbia-Basin-Research-West/cbrATLAS
│
├── RNetApp.Tests/                 # xUnit test suite
│   └── CoreTests/
│       └── AtlasDataModelTests.cs # Domain model tests
│
├── RNetApp.Solution.sln           # Solution file
└── README.md                      # This file
```

## Architecture

RNetApp uses a **Hexagonal (Onion) Architecture** with four decoupled layers:

```
┌─────────────────────────────────────┐
│         RNetApp.UI (WPF)            │  ← User interactions, MVVM
│    Windows Forms & Data Binding     │
└────────────────┬────────────────────┘
                 ↓
┌─────────────────────────────────────┐
│      RNetApp.Core (Domain)          │  ← Interfaces & Models
│   No external dependencies          │
└────────────────┬────────────────────┘
                 ↓
┌─────────────────────────────────────┐
│   RNetApp.Infrastructure (IO)       │  ← File parsing, R.NET
│   Concrete implementations          │
└────────────────┬────────────────────┘
                 ↓
┌─────────────────────────────────────┐
│   RNetApp.Resources (Static)        │  ← R scripts
│    ATLAS algorithms from GitHub     │
└─────────────────────────────────────┘
```

### Data Flow

1. **Ingest**: User selects ATLAS file via UI
2. **Parse**: `AtlasFileParser` (Infrastructure) reads and validates file → returns `AtlasDataModel` (Core)
3. **Process**: `RNetModelRunner` (Infrastructure) passes cleaned data to R scripts → executes algorithms via R.NET
4. **Visualize**: Results bound to UI via ViewModel, rendered via ScottPlot/LiveCharts2 or WebView2
5. **Export**: User can save results or generate reports

## Key Technologies

| Layer | Technology | Purpose |
|-------|-----------|---------|
| **UI Framework** | WPF (.NET 8) | Windows desktop application |
| **UI Pattern** | CommunityToolkit.Mvvm | Testable, maintainable MVVM implementation |
| **Core** | .NET 8 Standard Library | Domain models and interfaces |
| **Data Parsing** | CsvHelper, custom parsers | ATLAS file format support |
| **R Integration** | R.NET | In-process R engine execution |
| **Testing** | xUnit, Moq | Unit and integration tests |
| **Visualization** | ScottPlot, LiveCharts2, WebView2 | Native and web-based charting |

## Development Guide

### Adding a New R Script

1. Place R script in `RNetApp.Resources/R_Scripts/`
2. Create interface in `RNetApp.Core/Interfaces/` (e.g., `INewAnalysis`)
3. Implement wrapper in `RNetApp.Infrastructure/RInterop/`
4. Register in `App.xaml.cs`:
   ```csharp
   services.AddSingleton<INewAnalysis, NewAnalysisRunner>();
   ```
5. Use in ViewModels via dependency injection

### Adding a New Parser

1. Define data model in `RNetApp.Core/Models/`
2. Add parser to `RNetApp.Infrastructure/FileSystem/`
3. Implement `IParser` interface
4. Add integration test with sample file
5. Register in DI container

### Testing Best Practices

- **Unit tests** for Core models and logic
- **Integration tests** for file parsing and R integration
- **Mock** external dependencies (files, R engine)
- **Test pattern**: Arrange-Act-Assert

Example:
```csharp
[Fact]
public void Parser_ShouldCleanData_WhenGivenValidFile()
{
    // Arrange
    var parser = new AtlasFileParser();
    var testFile = "sample_atlas_data.csv";
    
    // Act
    var result = await parser.ParseAsync(testFile);
    
    // Assert
    Assert.NotNull(result);
    Assert.True(result.IsValid);
}
```

## Performance Considerations

- **R.NET Memory**: Explicitly dispose R objects to prevent memory leaks
- **Large Files**: Stream ATLAS files instead of loading fully into memory
- **Async Operations**: Use `async`/`await` to keep UI responsive during processing
- **Data Transfer**: Pre-filter and aggregate data in C# before sending to R

## Troubleshooting

### R.NET Connection Issues
- Ensure R is installed and in system PATH
- Check that R version is compatible with R.NET (typically R 3.5+)
- Verify R installation: `R --version` in PowerShell

### File Parsing Errors
- Validate ATLAS file format against expected schema
- Check file encoding (typically UTF-8)
- Review parsing logs in Debug output

### Memory Issues
- Monitor R object disposal in RModelRunner
- Profile application with dotTrace or similar tools
- Consider streaming large datasets instead of buffering

## Contributing

Contributions are welcome! Please:

1. Follow the existing code style and architecture patterns
2. Add tests for new features
3. Update documentation as needed
4. Use meaningful commit messages

For detailed development guidelines, see [.github/copilot-instructions.md](.github/copilot-instructions.md) and [CLAUDE.md](CLAUDE.md).

## Resources

- **ATLAS Algorithms**: [Columbia-Basin-Research-West/cbrATLAS](https://github.com/Columbia-Basin-Research-West/cbrATLAS)
- **R.NET Documentation**: [R.NET Wiki](https://rdotnet.fandom.com/wiki/R.NET_Documentation)
- **MVVM Toolkit**: [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet)
- **.NET 8 Docs**: [learn.microsoft.com/dotnet](https://learn.microsoft.com/dotnet)
- **xUnit Testing**: [xunit.net](https://xunit.net/)

## License

[Add your license here]

## Contact

[Add contact information or links]
