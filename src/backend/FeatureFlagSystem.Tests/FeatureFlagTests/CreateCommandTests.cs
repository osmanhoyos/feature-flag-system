using Bogus;
using FluentAssertions;
using MediatR;
using Moq;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.Create;
using UnoSquare.FeatureFlagSystem.Domain.Enums;
using UnoSquare.FeatureFlagSystem.Domain.Entities;

namespace UnoSquare.FeatureFlagSystem.Tests.FeatureFlagTests;

public class CreateCommandTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IPublisher> _publisherMock;
    private readonly Faker _faker;

    public CreateCommandTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _publisherMock = new Mock<IPublisher>();
        _faker = new Faker();
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsSuccessWithId()
    {
        // Arrange
        var command = new CreateCommand(
            Name: _faker.Commerce.ProductName(),
            Key: _faker.Lorem.Slug(),
            Description: _faker.Lorem.Sentence(),
            Type: FlagType.Boolean,
            CreatedBy: _faker.Internet.UserName()
        );
        var mockRepo = new Mock<IRepository<FeatureFlag>>();
        mockRepo.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<FeatureFlag>());
        _unitOfWorkMock.Setup(x => x.FeatureFlags).Returns(mockRepo.Object);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult(1));

        var handler = new CreateCommandHandler(_unitOfWorkMock.Object, _publisherMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();
        mockRepo.Verify(x => x.AddAsync(It.IsAny<FeatureFlag>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_EmptyName_ReturnsFailure()
    {
        // Arrange
        var command = new CreateCommand("", _faker.Lorem.Slug(), _faker.Lorem.Sentence(), FlagType.Boolean, _faker.Internet.UserName());
        var mockRepo = new Mock<IRepository<FeatureFlag>>();
        mockRepo.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<FeatureFlag>());
        _unitOfWorkMock.Setup(x => x.FeatureFlags).Returns(mockRepo.Object);

        var handler = new CreateCommandHandler(_unitOfWorkMock.Object, _publisherMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_EmptyKey_ReturnsFailure()
    {
        // Arrange
        var command = new CreateCommand(_faker.Commerce.ProductName(), "", _faker.Lorem.Sentence(), FlagType.Boolean, _faker.Internet.UserName());
        var mockRepo = new Mock<IRepository<FeatureFlag>>();
        mockRepo.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<FeatureFlag>());
        _unitOfWorkMock.Setup(x => x.FeatureFlags).Returns(mockRepo.Object);

        var handler = new CreateCommandHandler(_unitOfWorkMock.Object, _publisherMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
    }
}
