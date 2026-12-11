using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using UserService.Controllers;
using UserService.Models;
using UserService.Repositories;
using UserService.Messaging;

namespace UserServiceTests;

[TestClass]
public class UpdateUser
{
    private Mock<IUserRepository> _mockRepository;
    private Mock<ILogger<UserController>> _mockLogger;
    private UserController _controller;
    private Mock<IRabbitMqPublisher> _mockPublisher;

    private UserDTO userDto = new UserDTO(
        4,
        "Maria Jensen",
        "maria@mail.dk",
        "87654321",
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
    public async Task ReturnUpdatedUserWithOk()
    {
        // Arrange

        _mockRepository
            .Setup(r => r.Update(userDto))
            .ReturnsAsync(userDto);

        // Act
        var result = await _controller.Update(4,userDto);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
    }
    
    [TestMethod]
    public async Task UserNotFound()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.Update(userDto))
            .ReturnsAsync((UserDTO?)null);

        // Act
        var result = await _controller.Update(4,userDto);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundObjectResult));
    }
}