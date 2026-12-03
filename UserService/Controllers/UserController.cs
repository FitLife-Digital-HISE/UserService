using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using UserService.Models;
using UserService.Repositories;

namespace UserService.Controllers;

[ApiController]
[Route("/")]
public class UserController : ControllerBase
{
    private IUserRepository _userRepository;

    public UserController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    [HttpGet("version")]
    public IActionResult GetVersion()
    {
        var version = FileVersionInfo
            .GetVersionInfo(typeof(Program).Assembly.Location)
            .ProductVersion;

        return Ok(new
        {
            Service = "UserService",
            Version = version
        });
    }
    
    [HttpPost]
    public async Task<ActionResult<User?>> CreateUser(User user)
    {
        User newUser = await _userRepository.Add(user);
        return Ok(newUser);
    }

    [HttpGet]
    [Route("{id}")]
    public async Task<ActionResult<User?>> GetUserById(int id)
    {
        User? user = await _userRepository.GetById(id);
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }
        return Ok(user);
    }
}