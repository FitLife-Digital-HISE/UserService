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
    public async Task UpdateUser_ShouldReturnUpdatedUserWithOk()
    {
        // Arrange

        _mockRepository
            .Setup(r => r.Update(4, user))
            .ReturnsAsync(user);

        // Act
        var result = await _controller.UpdateUser(4, user);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
}