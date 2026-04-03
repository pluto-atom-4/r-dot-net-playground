using RNetApp.Core.Models;
using Xunit;

namespace RNetApp.Tests.CoreTests;

public class AtlasDataModelTests
{
    [Fact]
    public void AtlasDataModel_ShouldCreateWithDefaults()
    {
        // Arrange & Act
        var model = new AtlasDataModel();

        // Assert
        Assert.NotEmpty(model.Id);
        Assert.Equal(string.Empty, model.Name);
        Assert.Empty(model.Data);
        Assert.Empty(model.Metadata);
        Assert.False(model.IsValid);
        Assert.Empty(model.ValidationErrors);
    }

    [Fact]
    public void AtlasDataModel_ShouldSetProperties()
    {
        // Arrange
        var model = new AtlasDataModel
        {
            Name = "Test Data",
            IsValid = true
        };

        // Act
        model.Metadata.Add("Source", "TestFile.csv");

        // Assert
        Assert.Equal("Test Data", model.Name);
        Assert.True(model.IsValid);
        Assert.Single(model.Metadata);
    }
}
