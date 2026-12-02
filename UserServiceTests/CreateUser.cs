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
    public void ValidRegistration()
    {
        // Arrange
        var newUser = new User
        {
            Id = 4,
            Name = "Maria Sørensen",
            Email = "maria@mail.dk",
            Telephone = "44556677",
            Role = Roles.Member
        };
        _mockRepository
            .Setup(r => r.GetByEmail(newUser.Email))
            .Returns((User)null);
        
        _mockRepository
            .Setup(r => r.Add(newUser))
            .Returns(newUser);
        
        // Act
        var result = _controller.CreateUser(newUser);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
    }
}