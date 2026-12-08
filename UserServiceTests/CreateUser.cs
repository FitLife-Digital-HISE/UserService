using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using UserService.Controllers;
using UserService.Models;
using UserService.Repositories;
using Moq;
using UserService.Messaging;

namespace UserServiceTests;


[TestClass]
public sealed class CreateUser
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
    public async Task ValidRegistration()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.GetByEmail(user.Email))
            .ReturnsAsync((User?)null);
        
        _mockRepository
            .Setup(r => r.Create(user))
            .ReturnsAsync(user);
        // Act
        var result = await _controller.Create(user);
        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
    }
    
    [TestMethod]
    public async Task CreateUser_ShouldReturnBadRequestWhenEmailAlreadyExists()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.GetByEmail(user.Email))
            .ReturnsAsync(user);

        // Act
        var result = await _controller.Create(user);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));
    }
}