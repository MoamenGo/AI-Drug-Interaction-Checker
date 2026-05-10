#nullable enable

using DrugInteractionChecker.API.Services;
using DrugInteractionChecker.Domain.Enums;
using Microsoft.Extensions.Logging;
using Moq;

namespace DrugInteractionChecker.API.Tests.Services;

public class InteractionScoringTests
{
    private readonly InteractionScoringService _service;

    public InteractionScoringTests()
    {
        var loggerMock = new Mock<ILogger<InteractionScoringService>>();
        _service = new InteractionScoringService(loggerMock.Object);
    }

    /// <summary>
    /// Tests that "Critical" string maps to SeverityLevel.Critical.
    /// </summary>
    [Fact]
    public void SeverityLevel_Critical_MapsCorrectlyFromString()
    {
        // Act
        var result = _service.ParseSeverity("Critical");

        // Assert
        Assert.Equal(SeverityLevel.Critical, result);
    }

    /// <summary>
    /// Tests that an unknown severity string defaults to SeverityLevel.None.
    /// </summary>
    [Fact]
    public void UnknownSeverityString_DefaultsToNone()
    {
        // Act
        var result = _service.ParseSeverity("Unknown");

        // Assert
        Assert.Equal(SeverityLevel.None, result);
    }

    [Theory]
    [InlineData("None", SeverityLevel.None)]
    [InlineData("Mild", SeverityLevel.Mild)]
    [InlineData("Moderate", SeverityLevel.Moderate)]
    [InlineData("Severe", SeverityLevel.Severe)]
    [InlineData("Critical", SeverityLevel.Critical)]
    public void ParseSeverity_MapsAllValidValues(string input, SeverityLevel expected)
    {
        var result = _service.ParseSeverity(input);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("none", SeverityLevel.None)]
    [InlineData("critical", SeverityLevel.Critical)]
    [InlineData("SEVERE", SeverityLevel.Severe)]
    public void ParseSeverity_IsCaseInsensitive(string input, SeverityLevel expected)
    {
        var result = _service.ParseSeverity(input);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void ParseSeverity_NullInput_ReturnsNone()
    {
        var result = _service.ParseSeverity(null);
        Assert.Equal(SeverityLevel.None, result);
    }

    [Fact]
    public void ParseSeverity_EmptyString_ReturnsNone()
    {
        var result = _service.ParseSeverity("");
        Assert.Equal(SeverityLevel.None, result);
    }

    [Theory]
    [InlineData(SeverityLevel.None, 0)]
    [InlineData(SeverityLevel.Mild, 25)]
    [InlineData(SeverityLevel.Moderate, 50)]
    [InlineData(SeverityLevel.Severe, 75)]
    [InlineData(SeverityLevel.Critical, 100)]
    public void GetRiskScore_ReturnsCorrectValues(SeverityLevel severity, int expectedScore)
    {
        var score = _service.GetRiskScore(severity);
        Assert.Equal(expectedScore, score);
    }

    [Theory]
    [InlineData(SeverityLevel.None, false)]
    [InlineData(SeverityLevel.Mild, false)]
    [InlineData(SeverityLevel.Moderate, true)]
    [InlineData(SeverityLevel.Severe, true)]
    [InlineData(SeverityLevel.Critical, true)]
    public void RequiresClinicalReview_ReturnsCorrectValues(SeverityLevel severity, bool expected)
    {
        var result = _service.RequiresClinicalReview(severity);
        Assert.Equal(expected, result);
    }
}
