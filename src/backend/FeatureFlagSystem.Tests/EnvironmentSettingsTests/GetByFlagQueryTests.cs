using FluentAssertions;
using Moq;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.EnvironmentSettings.GetByFlag;
using UnoSquare.FeatureFlagSystem.Domain.Entities;
using EnvironmentEntity = UnoSquare.FeatureFlagSystem.Domain.Entities.Environment;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance.Repositories;

namespace UnoSquare.FeatureFlagSystem.Tests.EnvironmentSettingsTests;

public class GetByFlagQueryTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;

    public GetByFlagQueryTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
    }

    [Fact]
    public async Task Handle_FlagWithSettings_ReturnsAllEnvironmentSettings()
    {
        // Arrange
        var flagId = Guid.NewGuid();
        var devEnv = new EnvironmentEntity { Id = Guid.NewGuid(), Key = "dev", Name = "Development", IsActive = true, DisplayOrder = 1 };
        var prodEnv = new EnvironmentEntity { Id = Guid.NewGuid(), Key = "prod", Name = "Production", IsActive = true, DisplayOrder = 2 };

        var createParams1 = new FlagEnvironmentSetting.Operations.Create(
            FeatureFlagId: flagId,
            EnvironmentId: devEnv.Id,
            IsEnabled: true,
            RolloutPercentage: 100,
            TargetedUserIds: "[\"user1\",\"user2\"]",
            TargetedEmails: null
        );
        var setting1 = FlagEnvironmentSetting.Create(createParams1).Value;

        var createParams2 = new FlagEnvironmentSetting.Operations.Create(
            FeatureFlagId: flagId,
            EnvironmentId: prodEnv.Id,
            IsEnabled: false,
            RolloutPercentage: 0,
            TargetedUserIds: null,
            TargetedEmails: "[\"test@email.com\"]"
        );
        var setting2 = FlagEnvironmentSetting.Create(createParams2).Value;

        var mockEnvRepo = new Mock<IRepository<UnoSquare.FeatureFlagSystem.Domain.Entities.Environment>>();
        mockEnvRepo.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<UnoSquare.FeatureFlagSystem.Domain.Entities.Environment> { devEnv, prodEnv });

        var mockSettingsRepo = new Mock<IFlagEnvironmentSettingRepository>();
        mockSettingsRepo.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<FlagEnvironmentSetting> { setting1, setting2 });

        _unitOfWorkMock.Setup(x => x.Environments).Returns(mockEnvRepo.Object);
        _unitOfWorkMock.Setup(x => x.FlagEnvironmentSettings).Returns(mockSettingsRepo.Object);

        var query = new GetByFlagQuery(flagId);
        var handler = new GetByFlagHandler(_unitOfWorkMock.Object);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
        result.Value.Should().Contain(s => s.EnvironmentKey == "dev" && s.IsEnabled);
        result.Value.Should().Contain(s => s.EnvironmentKey == "prod" && !s.IsEnabled);
    }

    [Fact]
    public async Task Handle_FlagWithNoSettings_ReturnsEmptyList()
    {
        // Arrange
        var flagId = Guid.NewGuid();
        var devEnv = new EnvironmentEntity { Id = Guid.NewGuid(), Key = "dev", Name = "Development", IsActive = true, DisplayOrder = 1 };

        var mockEnvRepo = new Mock<IRepository<UnoSquare.FeatureFlagSystem.Domain.Entities.Environment>>();
        mockEnvRepo.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<UnoSquare.FeatureFlagSystem.Domain.Entities.Environment> { devEnv });

        var mockSettingsRepo = new Mock<IFlagEnvironmentSettingRepository>();
        mockSettingsRepo.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<FlagEnvironmentSetting>());

        _unitOfWorkMock.Setup(x => x.Environments).Returns(mockEnvRepo.Object);
        _unitOfWorkMock.Setup(x => x.FlagEnvironmentSettings).Returns(mockSettingsRepo.Object);

        var query = new GetByFlagQuery(flagId);
        var handler = new GetByFlagHandler(_unitOfWorkMock.Object);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ParsesJsonArraysCorrectly()
    {
        // Arrange
        var flagId = Guid.NewGuid();
        var devEnv = new EnvironmentEntity { Id = Guid.NewGuid(), Key = "dev", Name = "Development", IsActive = true, DisplayOrder = 1 };

        var createParams = new FlagEnvironmentSetting.Operations.Create(
            FeatureFlagId: flagId,
            EnvironmentId: devEnv.Id,
            IsEnabled: true,
            RolloutPercentage: 50,
            TargetedUserIds: "[\"user1\",\"user2\",\"user3\"]",
            TargetedEmails: "[\"email1@test.com\",\"email2@test.com\"]"
        );
        var setting = FlagEnvironmentSetting.Create(createParams).Value;

        var mockEnvRepo = new Mock<IRepository<UnoSquare.FeatureFlagSystem.Domain.Entities.Environment>>();
        mockEnvRepo.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<UnoSquare.FeatureFlagSystem.Domain.Entities.Environment> { devEnv });

        var mockSettingsRepo = new Mock<IFlagEnvironmentSettingRepository>();
        mockSettingsRepo.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<FlagEnvironmentSetting> { setting });

        _unitOfWorkMock.Setup(x => x.Environments).Returns(mockEnvRepo.Object);
        _unitOfWorkMock.Setup(x => x.FlagEnvironmentSettings).Returns(mockSettingsRepo.Object);

        var query = new GetByFlagQuery(flagId);
        var handler = new GetByFlagHandler(_unitOfWorkMock.Object);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(1);
        result.Value[0].TargetedUserIds.Should().HaveCount(3);
        result.Value[0].TargetedEmails.Should().HaveCount(2);
    }
}
