using Microsoft.AspNetCore.Mvc;
using Moq;
using UserService.Controllers;
using UserService.Models;
using UserService.Repositories;

namespace UserServiceTests;

[TestClass]
public class UpdateUser
{
    private Mock<IUserRepository> _mockRepository;
    private UserController _controller;

    private User user = new User(
        4,
        "Maria Sørensen",
        "maria@mail.dk",
        "44556677",
        User.Roles.Member
    );

    // Fælles setup til alle tests
    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<IUserRepository>();
        _controller = new UserController(_mockRepository.Object);
    }

    [TestMethod]
    public async Task ReturnUpdatedUserWithOk()
    {
        // Arrange

        _mockRepository
            .Setup(r => r.Update(user))
            .ReturnsAsync(user);

        // Act
        var result = await _controller.UpdateUser(4,user);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
    }
    
    [TestMethod]
    public async Task UserNotFound()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.Update(user))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _controller.UpdateUser(4,user);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundObjectResult));
    }
}