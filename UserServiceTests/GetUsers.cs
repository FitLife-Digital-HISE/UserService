using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using UserService.Controllers;
using UserService.Models;
using UserService.Repositories;
using UserService.Messaging;

namespace UserServiceTests;

[TestClass]
public class GetUsers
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
    public async Task ReturnCorrectUserWithId()
    {
        // Arrange

        _mockRepository
            .Setup(r => r.GetById(4))
            .ReturnsAsync(user);

        // Act
        var result = await _controller.GetById(4);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
    }

    [TestMethod]
    public async Task UserWithIdNotFound()
    {
        // Arrange
        int userId = 99;

        _mockRepository
            .Setup(r => r.GetById(userId))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _controller.GetById(userId);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundObjectResult));
    }

    [TestMethod]
    public async Task ReturnAllUsersWithOk()
    {
        // Arrange
        var user2 = new User(
            5,
            "Anders Nielsen",
            "anders@mail.dk",
            "11223344",
            "hashedPassword3",
            User.Roles.Member
        );

        var users = new List<User> { user, user2 };

        _mockRepository
            .Setup(r => r.GetAll())
            .ReturnsAsync(users);

        // Act
        var result = await _controller.GetAll();

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
    }
    
    [TestMethod]
    public async Task ReturnEmptyListWithOk()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.GetAll())
            .ReturnsAsync(new List<User>());

        // Act
        var result = await _controller.GetAll();

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));

        var okResult = (OkObjectResult)result.Result;
        var returnedUsers = (List<User>)okResult.Value!;

        Assert.AreEqual(0, returnedUsers.Count);
    }
}