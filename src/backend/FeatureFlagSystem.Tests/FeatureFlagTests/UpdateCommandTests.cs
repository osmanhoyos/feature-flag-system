using Bogus;
using FluentAssertions;
using MediatR;
using Moq;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.Update;
using UnoSquare.FeatureFlagSystem.Domain.Enums;
using UnoSquare.FeatureFlagSystem.Tests.Helpers;
using UnoSquare.FeatureFlagSystem.Domain.Entities;

namespace UnoSquare.FeatureFlagSystem.Tests.FeatureFlagTests;

public class UpdateCommandTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IPublisher> _publisherMock;
    private readonly Faker _faker;

    public UpdateCommandTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _publisherMock = new Mock<IPublisher>();
        _faker = new Faker();
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsSuccess()
    {
        // Arrange
        var existingFlag = FeatureFlagBuilder.Build();
        var command = new UpdateCommand(existingFlag.Id, _faker.Commerce.ProductName(), _faker.Lorem.Slug(), _faker.Lorem.Sentence(), FlagType.Boolean, _faker.Internet.UserName());
        var mockRepo = new Mock<IRepository<FeatureFlag>>();
        mockRepo.Setup(x => x.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingFlag);
        mockRepo.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<FeatureFlag>());
        _unitOfWorkMock.Setup(x => x.FeatureFlags).Returns(mockRepo.Object);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult(1));

        var handler = new UpdateCommandHandler(_unitOfWorkMock.Object, _publisherMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        mockRepo.Verify(x => x.UpdateAsync(It.IsAny<FeatureFlag>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_NonExistentFlag_ReturnsFailure()
    {
        // Arrange
        var command = new UpdateCommand(Guid.NewGuid(), _faker.Commerce.ProductName(), _faker.Lorem.Slug(), _faker.Lorem.Sentence(), FlagType.Boolean, _faker.Internet.UserName());
        var mockRepo = new Mock<IRepository<FeatureFlag>>();
        mockRepo.Setup(x => x.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((FeatureFlag?)null);
        _unitOfWorkMock.Setup(x => x.FeatureFlags).Returns(mockRepo.Object);

        var handler = new UpdateCommandHandler(_unitOfWorkMock.Object, _publisherMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_EmptyName_ReturnsFailure()
    {
        // Arrange
        var existingFlag = FeatureFlagBuilder.Build();
        var command = new UpdateCommand(existingFlag.Id, "", _faker.Lorem.Slug(), _faker.Lorem.Sentence(), FlagType.Boolean, _faker.Internet.UserName());
        var mockRepo = new Mock<IRepository<FeatureFlag>>();
        mockRepo.Setup(x => x.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingFlag);
        mockRepo.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<FeatureFlag> { existingFlag });
        _unitOfWorkMock.Setup(x => x.FeatureFlags).Returns(mockRepo.Object);

        var handler = new UpdateCommandHandler(_unitOfWorkMock.Object, _publisherMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
    }
}
