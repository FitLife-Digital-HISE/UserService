using Moq;
using Microsoft.AspNetCore.Mvc;
using UserService.Controllers;
using UserService.Models;
using UserService.Repositories;

namespace UserServiceTests;

[TestClass]
public class GetUsers
{
    private Mock<IUserRepository> _mockRepository;
    private UserController _controller;

    // Fælles setup til alle tests
    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<IUserRepository>();
        _controller = new UserController(_mockRepository.Object);
    }
    
    [TestMethod]
    public async Task ReturnCorrectUserWithId()
    {
        // Arrange
        var user = new User(
            4,
            "Maria Sørensen",
            "maria@mail.dk",
            "44556677",
            User.Roles.Member
        );
        
        _mockRepository
            .Setup(r => r.GetById(4))
            .ReturnsAsync(user);

        // Act
        var result = await _controller.GetUserById(4);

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
        var result = await _controller.GetUserById(userId);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundObjectResult));
    }
}