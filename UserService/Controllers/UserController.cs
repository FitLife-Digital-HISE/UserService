using Microsoft.AspNetCore.Mvc;
using UserService.Models;
using UserService.Repositories;

namespace UserService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private IUserRepository _userRepository;

    public UserController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    [HttpPost]
    public async Task<ActionResult<User?>> CreateUser(User user)
    {
        User? newUser = await _userRepository.Add(user);
        if (newUser == null)
        {
            return BadRequest("Email already exists");
        }
        return Ok(newUser);
    }

    [HttpGet]
    [Route("{id:int}")]
    public async Task<ActionResult<User?>> GetUserById(int id)
    {
        User? user = await _userRepository.GetById(id);
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }
        return Ok(user);
    }
    
    [HttpGet]
    public async Task<ActionResult<List<User>>> GetAllUsers()
    {
        List<User> users = await _userRepository.GetAll();
        return Ok(users);
    }
    
    [HttpPut("{id}")]
    public async Task<ActionResult<User?>> UpdateUser(int id, User user)
    {
        user.Id = id;
        User? updatedUser = await _userRepository.Update(user);

        if (updatedUser == null)
        {
            return NotFound(new { message = "User not found" });
        }

        return Ok(updatedUser);
    }
    
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUser(int id)
    {
        bool deleted = await _userRepository.Delete(id);

        if (!deleted)
        {
            return NotFound(new { message = "User not found" });
        }

        return Ok();
    }
}