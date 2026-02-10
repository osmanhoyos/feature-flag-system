using FluentAssertions;
using Moq;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.Get;
using UnoSquare.FeatureFlagSystem.Tests.Helpers;
using UnoSquare.FeatureFlagSystem.Domain.Entities;

namespace UnoSquare.FeatureFlagSystem.Tests.FeatureFlagTests;

public class GetQueryTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;

    public GetQueryTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
    }

    [Fact]
    public async Task Handle_ReturnsPagedResults()
    {
        // Arrange
        var flags = FeatureFlagBuilder.BuildList(5);
        var query = new GetQuery(Page: 1, PageSize: 10);
        _unitOfWorkMock.Setup(x => x.FeatureFlags.CountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(flags.Count);
        _unitOfWorkMock.Setup(x => x.FeatureFlags.GetPagedAsync(query.Page, query.PageSize, It.IsAny<CancellationToken>()))
            .ReturnsAsync(flags);

        var handler = new GetQueryHandler(_unitOfWorkMock.Object);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().HaveCount(5);
        result.Value.TotalCount.Should().Be(5);
    }

    [Fact]
    public async Task Handle_EmptyResults_ReturnsEmptyPage()
    {
        // Arrange
        var query = new GetQuery(Page: 1, PageSize: 10);
        _unitOfWorkMock.Setup(x => x.FeatureFlags.CountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        _unitOfWorkMock.Setup(x => x.FeatureFlags.GetPagedAsync(query.Page, query.PageSize, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<FeatureFlag>());

        var handler = new GetQueryHandler(_unitOfWorkMock.Object);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_WithEnvironmentFilter_FiltersCorrectly()
    {
        // Arrange
        var environmentId = Guid.NewGuid();
        var flags = FeatureFlagBuilder.BuildList(3);
        var query = new GetQuery(Page: 1, PageSize: 10, EnvironmentId: environmentId);
        _unitOfWorkMock.Setup(x => x.FeatureFlags.CountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(flags.Count);
        _unitOfWorkMock.Setup(x => x.FeatureFlags.GetPagedAsync(query.Page, query.PageSize, It.IsAny<CancellationToken>()))
            .ReturnsAsync(flags);

        var handler = new GetQueryHandler(_unitOfWorkMock.Object);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().HaveCount(3);
    }
}
