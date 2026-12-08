using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using UserService.Controllers;
using UserService.Models;
using UserService.Repositories;
using UserService.Messaging;

namespace UserServiceTests;
[TestClass]
public class DeleteUser
{
    private Mock<IUserRepository> _mockRepository;
    private Mock<ILogger<UserController>> _mockLogger;
    private UserController _controller;
    private Mock<IRabbitMqPublisher> _mockPublisher;

    private User user = new User(
        4,
        "Maria Jensen",
        "maria@mail.dk",
        "87654321",
        "hashedPassword2",
        User.Roles.Member
    );

    // Fælles setup til alle tests
    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<IUserRepository>();
        _mockLogger = new Mock<ILogger<UserController>>();
        _mockPublisher = new Mock<IRabbitMqPublisher>();

        _controller = new UserController(
            _mockLogger.Object,
            _mockRepository.Object,
            _mockPublisher.Object
        );
    }
    
    [TestMethod]
    public async Task ReturnNoContentWhenUserIsDeleted()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.GetById(user.Id))
            .ReturnsAsync(user);
        
        _mockRepository
            .Setup(r => r.Delete(user.Id))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(user.Id);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
    }
    
    [TestMethod]
    public async Task UserDoesNotExist()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.GetById(user.Id))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _controller.Delete(user.Id);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }
    
    [TestMethod]
    public async Task DeleteUser_ShouldPublishUserDeletedEvent()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.GetById(user.Id))
            .ReturnsAsync(user);

        _mockRepository
            .Setup(r => r.Delete(user.Id))
            .ReturnsAsync(true);

        // Act
        await _controller.Delete(user.Id);

        // Assert
        _mockPublisher.Verify(
            p => p.PublishAsync(
                "user/delete",
                It.IsAny<It.IsAnyType>()),
            Times.Once);
    }
}