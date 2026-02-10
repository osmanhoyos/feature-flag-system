using Bogus;
using FluentAssertions;
using MediatR;
using Moq;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.Delete;
using UnoSquare.FeatureFlagSystem.Tests.Helpers;
using UnoSquare.FeatureFlagSystem.Domain.Entities;

namespace UnoSquare.FeatureFlagSystem.Tests.FeatureFlagTests;

public class DeleteCommandTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IPublisher> _publisherMock;
    private readonly Faker _faker;

    public DeleteCommandTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _publisherMock = new Mock<IPublisher>();
        _faker = new Faker();
    }

    [Fact]
    public async Task Handle_ExistingFlag_ReturnsSuccess()
    {
        // Arrange
        var existingFlag = FeatureFlagBuilder.Build();
        var command = new DeleteCommand(existingFlag.Id, _faker.Internet.UserName());
        _unitOfWorkMock.Setup(x => x.FeatureFlags.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingFlag);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult(1));

        var handler = new DeleteCommandHandler(_unitOfWorkMock.Object, _publisherMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_NonExistentFlag_ReturnsFailure()
    {
        // Arrange
        var command = new DeleteCommand(Guid.NewGuid(), _faker.Internet.UserName());
        _unitOfWorkMock.Setup(x => x.FeatureFlags.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((FeatureFlag?)null);

        var handler = new DeleteCommandHandler(_unitOfWorkMock.Object, _publisherMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
    }
}
