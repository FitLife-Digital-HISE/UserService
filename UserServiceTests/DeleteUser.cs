using Microsoft.AspNetCore.Mvc;
using Moq;
using UserService.Controllers;
using UserService.Models;
using UserService.Repositories;

namespace UserServiceTests;
[TestClass]
public class DeleteUser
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
    public async Task ReturnOkWhenUserIsDeleted()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.Delete(user.Id))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.DeleteUser(user.Id);

        // Assert
        Assert.IsInstanceOfType(result, typeof(OkResult));
    }
    
    [TestMethod]
    public async Task UserDoesNotExist()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.Delete(user.Id))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.DeleteUser(user.Id);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));
    }
}