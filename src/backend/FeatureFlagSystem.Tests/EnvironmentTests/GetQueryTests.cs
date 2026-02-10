using FluentAssertions;
using Moq;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.Application.Features.Environment.Get;
using EnvironmentEntity = UnoSquare.FeatureFlagSystem.Domain.Entities.Environment;

namespace UnoSquare.FeatureFlagSystem.Tests.EnvironmentTests;

public class GetQueryTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;

    public GetQueryTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
    }

    [Fact]
    public async Task Handle_WithEnvironments_ReturnsPagedResult()
    {
        // Arrange
        var environments = new List<EnvironmentEntity>
        {
            new() { Id = Guid.NewGuid(), Name = "Development", Key = "dev", Description = "Dev env", IsActive = true, DisplayOrder = 1 },
            new() { Id = Guid.NewGuid(), Name = "Staging", Key = "staging", Description = "Staging env", IsActive = true, DisplayOrder = 2 },
            new() { Id = Guid.NewGuid(), Name = "Production", Key = "prod", Description = "Prod env", IsActive = true, DisplayOrder = 3 }
        };

        var mockRepo = new Mock<IRepository<EnvironmentEntity>>();
        mockRepo.Setup(x => x.CountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(environments.Count);
        mockRepo.Setup(x => x.GetPagedAsync(1, 100, It.IsAny<CancellationToken>()))
            .ReturnsAsync(environments);

        _unitOfWorkMock.Setup(x => x.Environments).Returns(mockRepo.Object);

        var query = new GetQuery(Page: 1, PageSize: 100);
        var handler = new GetQueryHandler(_unitOfWorkMock.Object);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().HaveCount(3);
        result.Value.TotalCount.Should().Be(3);
        result.Value.TotalPages.Should().Be(1);
        result.Value.Items.Should().AllSatisfy(x => x.IsActive.Should().BeTrue());
    }

    [Fact]
    public async Task Handle_EmptyEnvironments_ReturnsEmptyPagedResult()
    {
        // Arrange
        var mockRepo = new Mock<IRepository<EnvironmentEntity>>();
        mockRepo.Setup(x => x.CountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        mockRepo.Setup(x => x.GetPagedAsync(1, 100, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<EnvironmentEntity>());

        _unitOfWorkMock.Setup(x => x.Environments).Returns(mockRepo.Object);

        var query = new GetQuery(Page: 1, PageSize: 100);
        var handler = new GetQueryHandler(_unitOfWorkMock.Object);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().BeEmpty();
        result.Value.TotalCount.Should().Be(0);
        result.Value.TotalPages.Should().Be(0);
    }

    [Fact]
    public async Task Handle_Pagination_CalculatesCorrectTotalPages()
    {
        // Arrange
        var mockRepo = new Mock<IRepository<EnvironmentEntity>>();
        mockRepo.Setup(x => x.CountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(25);
        mockRepo.Setup(x => x.GetPagedAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<EnvironmentEntity>
            {
                new() { Id = Guid.NewGuid(), Name = "Dev", Key = "dev", Description = null, IsActive = true, DisplayOrder = 1 }
            });

        _unitOfWorkMock.Setup(x => x.Environments).Returns(mockRepo.Object);

        var query = new GetQuery(Page: 1, PageSize: 10);
        var handler = new GetQueryHandler(_unitOfWorkMock.Object);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalPages.Should().Be(3);
        result.Value.TotalCount.Should().Be(25);
    }
}
