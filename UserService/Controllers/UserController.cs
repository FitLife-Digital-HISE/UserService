using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using UserService.Models;
using UserService.Repositories;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using Microsoft.AspNetCore.Identity;

namespace UserService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private IUserRepository _userRepository;
    private readonly ILogger<UserController> _logger;

    public UserController(
        ILogger<UserController> logger,
        IUserRepository userRepository)
    {
        _logger = logger;
        _userRepository = userRepository;

        var hostName = System.Net.Dns.GetHostName();
        var ips = System.Net.Dns.GetHostAddresses(hostName);
        var _ipaddr = ips.First().MapToIPv4().ToString();
        _logger.LogInformation(1, $"UserService responding from {_ipaddr}");
    }
    
    [HttpGet("version")]
    public async Task<Dictionary<string, string>> GetVersion()
    {
        var properties = new Dictionary<string, string>();

        properties.Add("service", "User Service");

        var version = FileVersionInfo.GetVersionInfo(
            typeof(Program).Assembly.Location
        ).ProductVersion;

        properties.Add("version", version ?? "Unknown");

        try
        {
            var hostName = System.Net.Dns.GetHostName();

            var ips = await System.Net.Dns.GetHostAddressesAsync(hostName);

            var ipAddress = ips.First().MapToIPv4().ToString();

            properties.Add("hosted-at-address", ipAddress);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not resolve IP-address");

            properties.Add(
                "hosted-at-address",
                "Could not resolve IP-address"
            );
        }

        return properties;
    }
    
    [HttpPost]
    public async Task<ActionResult<User?>> Create(User user)
    {
        _logger.LogInformation("Creating user with email {Email}", user.Email);

        var hasher = new PasswordHasher<User>();
        user.PasswordHash = hasher.HashPassword(user, user.PasswordHash);

        User? newUser = await _userRepository.Create(user);

        if (newUser == null)
        {
            _logger.LogWarning("User with email {Email} already exists", user.Email);
            return BadRequest("Email already exists");
        }

        _logger.LogInformation("User with ID {UserId} was created", newUser.Id);

        return Ok(newUser);
    }
    
    [HttpGet("{email}")]
    public async Task<ActionResult<User?>> GetByEmail(string email)
    {
        _logger.LogInformation("Getting user with Email {Email}", email);

        User? user = await _userRepository.GetByEmail(email);

        if (user == null)
        {
            _logger.LogWarning("User with Email {Email} was not found", email);
            return NotFound(new { message = "User not found" });
        }

        _logger.LogInformation("User with Email {Email} was found", email);

        return Ok(user);
    }

    [HttpGet]
    [Route("{id:int}")]
    public async Task<ActionResult<User?>> GetById(int id)
    {
        _logger.LogInformation("Getting user with ID {UserId}", id);

        User? user = await _userRepository.GetById(id);

        if (user == null)
        {
            _logger.LogWarning("User with ID {UserId} was not found", id);
            return NotFound(new { message = "User not found" });
        }

        _logger.LogInformation("User with ID {UserId} was found", id);

        return Ok(user);
    }
    [HttpGet("{email}")]
    public async Task<ActionResult<User?>> GetByUsername(string email)
    {
        _logger.LogInformation("Getting user with email {Email}", email);

        User? user = await _userRepository.GetByEmail(email);

        if (user == null)
        {
            _logger.LogWarning("User with email {Email} was not found", email);
            return NotFound(new { message = "User not found" });
        }

        _logger.LogInformation("User with email {Email} was found", email);

        return Ok(user);
    }
    
    [HttpGet]
    public async Task<ActionResult<List<User>>> GetAll()
    {
        _logger.LogInformation("Getting all users");

        List<User> users = await _userRepository.GetAll();

        _logger.LogInformation("Retrieved {Count} users", users.Count);

        return Ok(users);
    }
    
    [HttpPut("{id:int}")]
    public async Task<ActionResult<User?>> Update(int id, User user)
    {
        _logger.LogInformation("Updating user with ID {UserId}", id);

        user.Id = id;
        User? updatedUser = await _userRepository.Update(user);

        if (updatedUser == null)
        {
            _logger.LogWarning("User with ID {UserId} was not found for update", id);
            return NotFound(new { message = "User not found" });
        }

        _logger.LogInformation("User with ID {UserId} was updated", id);

        return Ok(updatedUser);
    }
    
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        _logger.LogInformation("Deleting user with ID {UserId}", id);

        var existingUser = await _userRepository.GetById(id);

        if (existingUser == null)
        {
            _logger.LogWarning("User with ID {UserId} was not found for deletion", id);
            return NotFound();
        }

        bool deleted = await _userRepository.Delete(id);

        if (!deleted)
        {
            _logger.LogError("Failed to delete user with ID {UserId}", id);
            return StatusCode(500);
        }

        _logger.LogInformation("User with ID {UserId} was deleted", id);

        return NoContent();
    }
}