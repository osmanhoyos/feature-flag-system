using FluentAssertions;
using Moq;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.Application.Features.Tag.Get;
using UnoSquare.FeatureFlagSystem.Domain.Entities;

namespace UnoSquare.FeatureFlagSystem.Tests.TagTests;

public class GetQueryTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;

    public GetQueryTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
    }

    [Fact]
    public async Task Handle_WithTags_ReturnsPagedResult()
    {
        // Arrange
        var tags = new List<Tag>
        {
            new() { Id = Guid.NewGuid(), Name = "Production", Color = "#FF0000" },
            new() { Id = Guid.NewGuid(), Name = "Beta", Color = "#00FF00" },
            new() { Id = Guid.NewGuid(), Name = "Alpha", Color = "#0000FF" }
        };

        var mockRepo = new Mock<IRepository<Tag>>();
        mockRepo.Setup(x => x.CountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(tags.Count);
        mockRepo.Setup(x => x.GetPagedAsync(1, 100, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tags);

        _unitOfWorkMock.Setup(x => x.Tags).Returns(mockRepo.Object);

        var query = new GetQuery(Page: 1, PageSize: 100);
        var handler = new GetQueryHandler(_unitOfWorkMock.Object);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().HaveCount(3);
        result.Value.TotalCount.Should().Be(3);
        result.Value.TotalPages.Should().Be(1);
    }

    [Fact]
    public async Task Handle_EmptyTags_ReturnsEmptyPagedResult()
    {
        // Arrange
        var mockRepo = new Mock<IRepository<Tag>>();
        mockRepo.Setup(x => x.CountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        mockRepo.Setup(x => x.GetPagedAsync(1, 100, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Tag>());

        _unitOfWorkMock.Setup(x => x.Tags).Returns(mockRepo.Object);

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
    public async Task Handle_Pagination_ReturnsCorrectPage()
    {
        // Arrange
        var allTags = new List<Tag>
        {
            new() { Id = Guid.NewGuid(), Name = "Tag1", Color = "#111111" },
            new() { Id = Guid.NewGuid(), Name = "Tag2", Color = "#222222" }
        };
        var page2Tags = new List<Tag> { allTags[1] };

        var mockRepo = new Mock<IRepository<Tag>>();
        mockRepo.Setup(x => x.CountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(10);
        mockRepo.Setup(x => x.GetPagedAsync(2, 5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(page2Tags);

        _unitOfWorkMock.Setup(x => x.Tags).Returns(mockRepo.Object);

        var query = new GetQuery(Page: 2, PageSize: 5);
        var handler = new GetQueryHandler(_unitOfWorkMock.Object);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Page.Should().Be(2);
        result.Value.PageSize.Should().Be(5);
        result.Value.TotalPages.Should().Be(2);
    }
}
