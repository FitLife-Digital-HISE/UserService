using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.AspNetCore.Mvc;
using UserService.Controllers;
using UserService.Models;
using UserService.Repositories;
using Moq;

namespace UserServiceTests;


[TestClass]
public sealed class CreateUser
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
    public async Task ValidRegistration()
    {
        // Arrange
        var newUser = new User(
            4,
            "Maria Sørensen",
            "maria@mail.dk",
            "44556677",
            User.Roles.Member
        );
        _mockRepository
            .Setup(r => r.GetByEmail(newUser.Email))
            .ReturnsAsync((User?)null);
        
        _mockRepository
            .Setup(r => r.Add(newUser))
            .ReturnsAsync(newUser);
        // Act
        var result = await _controller.CreateUser(newUser);
        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
    }
}