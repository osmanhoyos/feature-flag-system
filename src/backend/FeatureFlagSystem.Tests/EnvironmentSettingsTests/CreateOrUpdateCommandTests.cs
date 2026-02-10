using Bogus;
using FluentAssertions;
using Moq;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance.Repositories;
using UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.EnvironmentSettings.CreateOrUpdate;
using UnoSquare.FeatureFlagSystem.Domain.Entities;
using EnvironmentEntity = UnoSquare.FeatureFlagSystem.Domain.Entities.Environment;
using UnoSquare.FeatureFlagSystem.Tests.Helpers;

namespace UnoSquare.FeatureFlagSystem.Tests.EnvironmentSettingsTests;

public class CreateOrUpdateCommandTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Faker _faker;

    public CreateOrUpdateCommandTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _faker = new Faker();
    }

    [Fact]
    public async Task Handle_NewSetting_CreatesSuccessfully()
    {
        // Arrange
        var flag = FeatureFlagBuilder.Build();
        var environment = new EnvironmentEntity { Id = Guid.NewGuid(), Key = "dev", Name = "Development" };
        var command = new CreateOrUpdateCommand(flag.Id, environment.Id, true, 50, new List<string> { "user1" }, new List<string> { "test@test.com" });
        
        var mockFlagRepo = new Mock<IRepository<FeatureFlag>>();
        mockFlagRepo.Setup(x => x.GetByIdAsync(command.FeatureFlagId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(flag);
        
        var mockEnvRepo = new Mock<IRepository<UnoSquare.FeatureFlagSystem.Domain.Entities.Environment>>();
        mockEnvRepo.Setup(x => x.GetByIdAsync(command.EnvironmentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(environment);
        
        var mockSettingsRepo = new Mock<IFlagEnvironmentSettingRepository>();
        mockSettingsRepo.Setup(x => x.GetByFlagAndEnvironmentAsync(command.FeatureFlagId, command.EnvironmentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((FlagEnvironmentSetting?)null);
        
        _unitOfWorkMock.Setup(x => x.FeatureFlags).Returns(mockFlagRepo.Object);
        _unitOfWorkMock.Setup(x => x.Environments).Returns(mockEnvRepo.Object);
        _unitOfWorkMock.Setup(x => x.FlagEnvironmentSettings).Returns(mockSettingsRepo.Object);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult(1));

        var handler = new CreateOrUpdateHandler(_unitOfWorkMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        mockSettingsRepo.Verify(x => x.AddAsync(It.IsAny<FlagEnvironmentSetting>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ExistingSetting_UpdatesSuccessfully()
    {
        // Arrange
        var flag = FeatureFlagBuilder.Build();
        var environment = new EnvironmentEntity { Id = Guid.NewGuid(), Key = "dev", Name = "Development" };
        var createParams = new FlagEnvironmentSetting.Operations.Create(
            FeatureFlagId: flag.Id,
            EnvironmentId: environment.Id,
            IsEnabled: true,
            RolloutPercentage: 30,
            TargetedUserIds: null,
            TargetedEmails: null
        );
        var existingSetting = FlagEnvironmentSetting.Create(createParams).Value;
        var command = new CreateOrUpdateCommand(flag.Id, environment.Id, false, 100, new List<string> { "user3" }, null);
        
        var mockFlagRepo = new Mock<IRepository<FeatureFlag>>();
        mockFlagRepo.Setup(x => x.GetByIdAsync(command.FeatureFlagId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(flag);
        
        var mockEnvRepo = new Mock<IRepository<UnoSquare.FeatureFlagSystem.Domain.Entities.Environment>>();
        mockEnvRepo.Setup(x => x.GetByIdAsync(command.EnvironmentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(environment);
        
        var mockSettingsRepo = new Mock<IFlagEnvironmentSettingRepository>();
        mockSettingsRepo.Setup(x => x.GetByFlagAndEnvironmentAsync(command.FeatureFlagId, command.EnvironmentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingSetting);
        mockSettingsRepo.Setup(x => x.UpdateAsync(It.IsAny<FlagEnvironmentSetting>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        
        _unitOfWorkMock.Setup(x => x.FeatureFlags).Returns(mockFlagRepo.Object);
        _unitOfWorkMock.Setup(x => x.Environments).Returns(mockEnvRepo.Object);
        _unitOfWorkMock.Setup(x => x.FlagEnvironmentSettings).Returns(mockSettingsRepo.Object);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult(1));

        var handler = new CreateOrUpdateHandler(_unitOfWorkMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        mockSettingsRepo.Verify(x => x.GetByFlagAndEnvironmentAsync(command.FeatureFlagId, command.EnvironmentId, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_NonExistentFlag_ReturnsFailure()
    {
        // Arrange
        var environment = new EnvironmentEntity { Id = Guid.NewGuid(), Key = "dev", Name = "Development" };
        var command = new CreateOrUpdateCommand(Guid.NewGuid(), environment.Id, true, 50, null, null);
        var mockFlagRepo = new Mock<IRepository<FeatureFlag>>();
        mockFlagRepo.Setup(x => x.GetByIdAsync(command.FeatureFlagId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((FeatureFlag?)null);
        _unitOfWorkMock.Setup(x => x.FeatureFlags).Returns(mockFlagRepo.Object);

        var handler = new CreateOrUpdateHandler(_unitOfWorkMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
    }
}
