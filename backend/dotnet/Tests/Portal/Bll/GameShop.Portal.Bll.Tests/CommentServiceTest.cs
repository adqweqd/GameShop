using GameShop.Dal.Common.Interfaces;
using GameShop.Dal.Common.ValueObjects;
using GameShop.Messages.Bll.Interfaces;
using GameShop.Messages.SharedContracts.Messages.Comment;
using GameShop.Messages.SharedContracts.ValueOgjects;
using GameShop.Portal.Bll.Implementation.Comment;
using GameShop.Portal.Contracts.Entities.Comments;
using GameShop.Portal.Dal.Interfaces.Comment;
using GameShop.Portal.Dal.Persistence;
using GameShop.Portal.SharedContracts.Dto.Comment;
using GameShop.Portal.SharedContracts.Requests.Comments;
using GameShop.Portal.SharedContracts.Requests.Comments.Comment;
using GameShop.Portal.SharedContracts.ValueObjects.Comments;
using GameShop.Users.Contracts.ValueObjects;
using GameShop.WebApi.Common.Exceptions;
using MapsterMapper;
using Minio.Exceptions;
using GameShop.SharedContracts.Common;
using Moq;

namespace GameShop.Portal.Bll.Tests;

public class CommentServiceTests
{
    private readonly Mock<ICommentProvider> _commentProviderMock;
    private readonly Mock<IUnitOfWork<PortalDbContext>> _uowMock;
    private readonly Mock<IUserContext> _userContextMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<IMessageService> _messageServiceMock;
    private readonly CommentService _service;

    public CommentServiceTests()
    {
        
        _commentProviderMock = new Mock<ICommentProvider>();
        _uowMock = new Mock<IUnitOfWork<PortalDbContext>>();
        _userContextMock = new Mock<IUserContext>();
        _mapperMock = new Mock<IMapper>();
        _messageServiceMock = new Mock<IMessageService>();

        
        _service = new CommentService(  
            _commentProviderMock.Object,
            _uowMock.Object,
            _userContextMock.Object,
            _mapperMock.Object,
            _messageServiceMock.Object
        );
    }

    [Fact]
    public async Task UpdateAsync_CommentNotFound_ThrowsEntityNotFoundException()
    {
        //Arrange
        int commentId = 777;
        var request = new UpdateCommentRequest ( "Сообщение")  ;
        
        _commentProviderMock
            .Setup(c => c.GetAsync(commentId, It.IsAny<EntityTrackingType>()))
            .ReturnsAsync((Comment)null!);
        
        //Act+Assert
        await Assert.ThrowsAsync<EntityNotFoundException>(() => 
            _service.UpdateAsync(commentId, request));
        
        _messageServiceMock.Verify(p => p.Publish(It.IsAny<CommentChangedMessage>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_UserIsNotAuthor_ThrowsAccessDeniedException()
    {
        //Arrange
        int commentId = 1;
        Guid currentUserId = Guid.NewGuid();
        Guid authorUserId = Guid.NewGuid(); 
        var request = new UpdateCommentRequest ("Новое сообщение");
        
        var commentFromDb = new Comment 
        { 
            Id = commentId, 
            UserId = authorUserId, 
            Message = "Оригинальное сообщение" 
        };
    
        _userContextMock.Setup(x => x.UserId).Returns(currentUserId);
        _commentProviderMock
            .Setup(x => x.GetAsync(commentId, It.IsAny<EntityTrackingType>()))
            .ReturnsAsync(commentFromDb);
        
        //Act+Assert
        await Assert.ThrowsAsync<AccessDeniedException>(() => 
            _service.UpdateAsync(commentId, request));
        
        _commentProviderMock.Verify(x => x.UpdateAsync(It.IsAny<Comment>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ValidRequest_UpdatesAndReturns()
    {
        //Arrange
        int commentId = 5;
        Guid currentUserId = Guid.NewGuid();
        
        var request = new UpdateCommentRequest("Новое сообщение");
        var commentFromDb = new Comment
        {
            Id = commentId,
            UserId = currentUserId,
            Message = "Оригинал"
        };
        
        _userContextMock.Setup(x => x.UserId).Returns(currentUserId);
        
        _commentProviderMock.Setup(x => x.GetAsync(commentId, It.IsAny<EntityTrackingType>()))
                            .ReturnsAsync(commentFromDb);
        
        _commentProviderMock.Setup(x => x.UpdateAsync(It.IsAny<Comment>()))
            .ReturnsAsync((Comment c) => c);

        _mapperMock.Setup(x => x.Map<CommentDto>(It.IsAny<Comment>())).Returns(
            new CommentDto(
                Id: 5,
                GameId: 1,
                UserId: Guid.NewGuid(),
                UserName: "ТестовыйПользователь",
                UserAvatarUrl: "",
                Message: request.Message,
                LikesCount: 0,
                DislikesCount: 0,
                IsEdited: true,
                CreatedDt: DateTimeOffset.UtcNow,
                UpdatedDt: null,
                RepliesCount: 0)
            );
        
        //Act
       var result =await _service.UpdateAsync(commentId, request);
       
       //Assert
       Assert.NotNull(result);
       Assert.Equal(request.Message, commentFromDb.Message); 
       Assert.True(commentFromDb.IsEdited);

       _messageServiceMock.Verify(p => p.Publish(It.IsAny<CommentChangedMessage>()), Times.Once);
    }


    [Fact]
    public async Task VoteAsync_VoteIsNull_AddNewVote()
    {
        //Arrange
        var currentUserId = Guid.NewGuid();
        var authorId = Guid.NewGuid(); 
        int commentId = 5;
        bool isLike = true;
        
        var request = new VoteCommentRequest(commentId, isLike);
        var commentFromDb = new Comment
        {
            Id = commentId,
            UserId = authorId, 
            GameId = 1,
            LikesCount = 10,
            DislikesCount = 5
        };
        
        _uowMock.Setup(x => x.ExecuteAsync(
                      It.IsAny<Func<Task>>(),
                It.IsAny<CancellationToken>())) 
            .Callback<Func<Task>, CancellationToken>((action, ct) =>  action())
            .Returns(Task.CompletedTask);
        
        _userContextMock.Setup(x => x.UserId).Returns(currentUserId);
        
        _commentProviderMock.Setup(x => x.GetAsync(commentId, It.IsAny<EntityTrackingType>()))
            .ReturnsAsync(commentFromDb);
        
        _commentProviderMock.Setup(x => x.GetVoteAsync(It.IsAny<VoteCommentDalRequest>()))
            .ReturnsAsync((CommentVote?)null);
        
        //Act
        await _service.VoteAsync(request);
        
        //Assert
        Assert.Equal(11, commentFromDb.LikesCount);
        
        _commentProviderMock.Verify(x => x.AddVoteAsync(It.Is<CommentVote>(v => 
            v.CommentId == commentId && 
            v.UserId == currentUserId && 
            v.IsLike == isLike)), Times.Once);
        
        _commentProviderMock.Verify(x => x.UpdateCommentStatsAsync(commentId, 1, 0), Times.Once);
    }

    [Fact]
    public async Task VoteAsync_DoubleLikeClick_RemoveVote()
    {
        //Arrange
        var currentUserId = Guid.NewGuid();
        var authorId = Guid.NewGuid(); 
        int commentId = 5;
        bool isLike = true;
        
        var request = new VoteCommentRequest(commentId, isLike);
        var dalRequest = new VoteCommentDalRequest(commentId,  currentUserId, isLike);
        
        var commentFromDb = new Comment
        {
            Id = commentId,
            UserId = authorId, 
            GameId = 1,
            LikesCount = 10,
            DislikesCount = 5
        };
        var existingVote = new CommentVote
        {
            IsLike = true,
            CommentId = commentId,
            UserId = currentUserId,
        };
        
        _userContextMock.Setup(x => x.UserId).Returns(currentUserId);
        _commentProviderMock.Setup(x => x.GetVoteAsync(It.IsAny<VoteCommentDalRequest>())).ReturnsAsync(existingVote); 
        _commentProviderMock.Setup(x => x.GetAsync(commentId, It.IsAny<EntityTrackingType>()))
                            .ReturnsAsync(commentFromDb);
        
        _uowMock.Setup(x => x.ExecuteAsync(
                It.IsAny<Func<Task>>(),
                It.IsAny<CancellationToken>())) 
            .Callback<Func<Task>, CancellationToken>((action, ct) =>  action())
            .Returns(Task.CompletedTask);
        
        //Act
        await _service.VoteAsync(request);
        
        //Assert
        Assert.Equal(9, commentFromDb.LikesCount);
        Assert.Equal(5, commentFromDb.DislikesCount);
        
        _commentProviderMock.Verify(x => x.RemoveVoteAsync(existingVote), Times.Once);
        _commentProviderMock.Verify(x => x.AddVoteAsync(It.IsAny<CommentVote>()), Times.Never);
        _commentProviderMock.Verify(x => x.UpdateCommentStatsAsync(commentId, -1, 0), Times.Once);
        
        _messageServiceMock.Verify(x => x.Publish(It.Is<CommentStatsChangedMessage>(m => 
            m.CommentId == commentId && m.LikesCount == 9)), Times.Once);
    }

    [Fact]
    public async Task VoteAsync_ExistingLikeNewDislike_SwapsVotes()
    {
        //Arrange
        var currentUserId = Guid.NewGuid();
        var authorId = Guid.NewGuid(); 
        int commentId = 5;
        bool isLike = false;
        
        var request = new VoteCommentRequest(commentId, isLike);
        var dalRequest = new VoteCommentDalRequest(commentId,  currentUserId, isLike);
        
        var commentFromDb = new Comment
        {
            Id = commentId,
            UserId = authorId, 
            GameId = 1,
            LikesCount = 10,
            DislikesCount = 5
        };
        
        var existingVote = new CommentVote
        {
            IsLike = true,
            CommentId = commentId,
            UserId = currentUserId,
        };
        
        _userContextMock.Setup(x => x.UserId).Returns(currentUserId);
        
        _commentProviderMock.Setup(x => x.GetAsync(commentId, It.IsAny<EntityTrackingType>()))
            .ReturnsAsync(commentFromDb);
        
        _uowMock.Setup(x => x.ExecuteAsync(
                It.IsAny<Func<Task>>(),
                It.IsAny<CancellationToken>())) 
            .Callback<Func<Task>, CancellationToken>((action, ct) =>  action())
            .Returns(Task.CompletedTask);

        _commentProviderMock.Setup(x => x.GetVoteAsync(It.IsAny<VoteCommentDalRequest>())).ReturnsAsync(existingVote); 
        
        //Act
        await _service.VoteAsync(request);
        
        //Assert
        Assert.Equal(6, commentFromDb.DislikesCount);
        Assert.Equal(9, commentFromDb.LikesCount);
        
        _commentProviderMock.Verify(x => x.UpdateCommentStatsAsync(commentId, -1, 1), Times.Once);
        _commentProviderMock.Verify(x => x.RemoveVoteAsync(existingVote), Times.Once);
        _commentProviderMock.Verify(x => x.AddVoteAsync(It.Is<CommentVote>(c => 
            c.IsLike == isLike &&
            c.CommentId == commentId &&
            c.UserId == currentUserId)), Times.Once);
        
        _messageServiceMock.Verify(x => x.Publish(It.Is<CommentStatsChangedMessage>(m => 
            m.LikesCount == 9 && m.DislikesCount == 6)), Times.Once);
    }
    
    [Fact]
    public async Task VoteAsync_VoteAuthorComment_ThrowsException()
    {
        //Arrange
        var authorId = Guid.NewGuid();
        var request = new VoteCommentRequest(5, true);
        var myComment = new Comment 
        { 
            Id = 5, 
            UserId = authorId 
        };

        _userContextMock.Setup(x => x.UserId).Returns(authorId);
        _commentProviderMock.Setup(x => x.GetAsync(5, It.IsAny<EntityTrackingType>()))
            .ReturnsAsync(myComment);
        
        _uowMock.Setup(x => x.ExecuteAsync(It.IsAny<Func<Task>>(), It.IsAny<CancellationToken>()))
                                                     .Returns<Func<Task>, CancellationToken>((action, ct) => action());
        
        //Act+Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _service.VoteAsync(request));
        
        Assert.Equal("Нельзя голосовать за свой комментарий", exception.Message);
        
        _commentProviderMock.Verify(x => x.AddVoteAsync(It.IsAny<CommentVote>()), Times.Never);
    }
    
    [Fact]
    public async Task CreateCommentAsync_ValidRequest_ReturnsAndPublishesMessage()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new CreateCommentRequest(GameId: 1, Message: "Привет", ParentId: null);
        var createdEntity = new Comment
        {
            Id = 10,
            GameId = 1,
            Message = "Привет",
            UserId = userId,
            ParentId = null,
            CreatedDt = DateTimeOffset.UtcNow,
            LikesCount = 0,
            DislikesCount = 0
        };
        var expectedDto = new CommentDto(
            Id: 10,
            GameId: 1,
            UserId: userId,
            UserName: "ТестовыйПользователь",
            UserAvatarUrl: "",
            Message: "Привет",
            LikesCount: 0,
            DislikesCount: 0,
            IsEdited: false,
            CreatedDt: DateTimeOffset.UtcNow,
            UpdatedDt: null,
            RepliesCount: 0
        );

        _userContextMock.Setup(x => x.UserId).Returns(userId);
        _commentProviderMock.Setup(x => x.CreateAsync(It.IsAny<Comment>()))
            .ReturnsAsync(createdEntity);
        _mapperMock.Setup(x => x.Map<CommentDto>(createdEntity)).Returns(expectedDto);
        _messageServiceMock.Setup(x => x.Publish(It.IsAny<CommentChangedMessage>()))
            .Returns(Task.CompletedTask); 

        // Act
        var result = await _service.CreateCommentAsync(request);

        // Assert
        _commentProviderMock.Verify(x => x.CreateAsync(It.Is<Comment>(c =>
            c.UserId == userId &&
            c.Message == request.Message &&
            c.GameId == request.GameId &&
            c.ParentId == request.ParentId &&
            c.LikesCount == 0 &&
            c.DislikesCount == 0 &&
            c.CreatedDt != default)), Times.Once);

        _messageServiceMock.Verify(x => x.Publish(It.Is<CommentChangedMessage>(m =>
            m.ActionType == EntityActionType.Created &&
            m.CommentId == 10 &&
            m.GameId == 1)), Times.Once);

        Assert.NotNull(result);
    }
    
    
    [Fact]
    public async Task GetCommentsAsync_ValidRequest_ReturnPaginatedList()
    {
        // Arrange
        var request = new GetCommentsRequest(
            GameId: 1,
            ParentId: null,
            SortBy: CommentSortBy.CreatedDt, 
            SortMode: OrderByMode.Desc,
            Take: 10,
            Skip: 0
        );
    
        var comments = new List<Comment> 
        { 
            new Comment { Id = 1, Message = "Первый комментарий", GameId = 1 },
            new Comment { Id = 2, Message = "Второй комментарий", GameId = 1 }
        };
        
        var pagedDataFromDal = new PaginatedList<Comment>(
            Items: comments,
            Take: request.Take,
            Skip: request.Skip,
            TotalCount: 2
        );
        
        var expectedDtoItems = comments.Select(c => new CommentDto(
            Id: c.Id,
            GameId: c.GameId,
            UserId: Guid.NewGuid(),
            UserName: "TestUser",
            UserAvatarUrl: "",
            Message: c.Message,
            LikesCount: 0,
            DislikesCount: 0,
            IsEdited: false,
            CreatedDt: DateTimeOffset.UtcNow,
            UpdatedDt: null,
            RepliesCount: 0
        )).ToList();
    
        var pagedDtoResult = new PaginatedList<CommentDto>(
            Items: expectedDtoItems,
            Take: request.Take,
            Skip: request.Skip,
            TotalCount: 2
        );
    
       
        _commentProviderMock.Setup(x => x.GetCommentsAsync(request))
            .ReturnsAsync(pagedDataFromDal);
        _mapperMock.Setup(x => x.Map<PaginatedList<CommentDto>>(pagedDataFromDal))
            .Returns(pagedDtoResult);
    
        // Act
        var result = await _service.GetCommentsAsync(request);
    
        // Assert
        Assert.NotNull(result);
        
        _commentProviderMock.Verify(x => x.GetCommentsAsync(request), Times.Once);
        _mapperMock.Verify(x => x.Map<PaginatedList<CommentDto>>(pagedDataFromDal), Times.Once);
    }
}