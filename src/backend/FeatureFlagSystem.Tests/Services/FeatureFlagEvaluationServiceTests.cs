using FluentAssertions;
using UnoSquare.FeatureFlagSystem.Domain.Services;

namespace UnoSquare.FeatureFlagSystem.Tests.Services;

public class FeatureFlagEvaluationServiceTests
{
    private readonly FeatureFlagEvaluationService _service;

    public FeatureFlagEvaluationServiceTests()
    {
        _service = new FeatureFlagEvaluationService();
    }

    [Fact]
    public void Evaluate_FlagDisabled_ReturnsFalse()
    {
        // Arrange
        var isEnabled = false;
        var rolloutPercentage = 100;
        var targetedUserIds = new List<string>();
        var targetedEmails = new List<string>();
        var flagKey = "test-flag";

        // Act
        var result = _service.Evaluate(isEnabled, rolloutPercentage, targetedUserIds, targetedEmails, flagKey);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void Evaluate_FlagEnabledWithFullRollout_ReturnsTrue()
    {
        // Arrange
        var isEnabled = true;
        var rolloutPercentage = 100;
        var targetedUserIds = new List<string>();
        var targetedEmails = new List<string>();
        var flagKey = "test-flag";

        // Act
        var result = _service.Evaluate(isEnabled, rolloutPercentage, targetedUserIds, targetedEmails, flagKey);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Evaluate_TargetedUserId_ReturnsTrue()
    {
        // Arrange
        var isEnabled = true;
        var rolloutPercentage = 0;
        var targetedUserIds = new List<string> { "user123", "user456" };
        var targetedEmails = new List<string>();
        var flagKey = "beta-feature";
        var userId = "user123";

        // Act
        var result = _service.Evaluate(isEnabled, rolloutPercentage, targetedUserIds, targetedEmails, flagKey, userId);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Evaluate_NotTargetedUserId_ReturnsFalse()
    {
        // Arrange
        var isEnabled = true;
        var rolloutPercentage = 0;
        var targetedUserIds = new List<string> { "user123", "user456" };
        var targetedEmails = new List<string>();
        var flagKey = "beta-feature";
        var userId = "user999";

        // Act
        var result = _service.Evaluate(isEnabled, rolloutPercentage, targetedUserIds, targetedEmails, flagKey, userId);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void Evaluate_TargetedEmail_ReturnsTrue()
    {
        // Arrange
        var isEnabled = true;
        var rolloutPercentage = 0;
        var targetedUserIds = new List<string>();
        var targetedEmails = new List<string> { "admin@example.com", "superuser@example.com" };
        var flagKey = "admin-feature";
        var email = "admin@example.com";

        // Act
        var result = _service.Evaluate(isEnabled, rolloutPercentage, targetedUserIds, targetedEmails, flagKey, email: email);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Evaluate_ConsistentHashingIsStable()
    {
        // Arrange
        var isEnabled = true;
        var rolloutPercentage = 50;
        var targetedUserIds = new List<string>();
        var targetedEmails = new List<string>();
        var flagKey = "gradual-rollout";
        var userId = "test-user-123";

        // Act
        var result1 = _service.Evaluate(isEnabled, rolloutPercentage, targetedUserIds, targetedEmails, flagKey, userId);
        var result2 = _service.Evaluate(isEnabled, rolloutPercentage, targetedUserIds, targetedEmails, flagKey, userId);
        var result3 = _service.Evaluate(isEnabled, rolloutPercentage, targetedUserIds, targetedEmails, flagKey, userId);

        // Assert
        result1.Should().Be(result2);
        result2.Should().Be(result3);
    }

    [Fact]
    public void Evaluate_DifferentUsersGetDifferentResults()
    {
        // Arrange
        var isEnabled = true;
        var rolloutPercentage = 50;
        var targetedUserIds = new List<string>();
        var targetedEmails = new List<string>();
        var flagKey = "gradual-rollout";
        var resultsCount = 0;
        var totalUsers = 100;

        // Act
        for (int i = 0; i < totalUsers; i++)
        {
            var userId = $"user-{i}";
            var result = _service.Evaluate(isEnabled, rolloutPercentage, targetedUserIds, targetedEmails, flagKey, userId);
            if (result) resultsCount++;
        }

        // Assert
        resultsCount.Should().BeGreaterThan(30).And.BeLessThan(70);
    }
}
