using FluentAssertions;
using Moq;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.EnvironmentSettings.Delete;
using UnoSquare.FeatureFlagSystem.Domain.Entities;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance.Repositories;

namespace UnoSquare.FeatureFlagSystem.Tests.EnvironmentSettingsTests;

public class DeleteCommandTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;

    public DeleteCommandTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
    }

    [Fact]
    public async Task Handle_ExistingSetting_DeletesSuccessfully()
    {
        // Arrange
        var flagId = Guid.NewGuid();
        var envId = Guid.NewGuid();
        var createParams = new FlagEnvironmentSetting.Operations.Create(
            FeatureFlagId: flagId,
            EnvironmentId: envId,
            IsEnabled: true,
            RolloutPercentage: 50,
            TargetedUserIds: null,
            TargetedEmails: null
        );
        var setting = FlagEnvironmentSetting.Create(createParams).Value;
        var command = new DeleteCommand(flagId, envId);

        var mockSettingsRepo = new Mock<IFlagEnvironmentSettingRepository>();
        mockSettingsRepo.Setup(x => x.GetByFlagAndEnvironmentAsync(flagId, envId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(setting);
        mockSettingsRepo.Setup(x => x.DeleteAsync(It.IsAny<FlagEnvironmentSetting>(), It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult(0));

        _unitOfWorkMock.Setup(x => x.FlagEnvironmentSettings).Returns(mockSettingsRepo.Object);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult(1));

        var handler = new DeleteHandler(_unitOfWorkMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeTrue();
        mockSettingsRepo.Verify(x => x.DeleteAsync(setting, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_NonExistentSetting_ReturnsFailure()
    {
        // Arrange
        var flagId = Guid.NewGuid();
        var envId = Guid.NewGuid();
        var command = new DeleteCommand(flagId, envId);

        var mockSettingsRepo = new Mock<IFlagEnvironmentSettingRepository>();
        mockSettingsRepo.Setup(x => x.GetByFlagAndEnvironmentAsync(flagId, envId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((FlagEnvironmentSetting?)null);

        _unitOfWorkMock.Setup(x => x.FlagEnvironmentSettings).Returns(mockSettingsRepo.Object);

        var handler = new DeleteHandler(_unitOfWorkMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be("Setting.NotFound");
        mockSettingsRepo.Verify(x => x.DeleteAsync(It.IsAny<FlagEnvironmentSetting>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
