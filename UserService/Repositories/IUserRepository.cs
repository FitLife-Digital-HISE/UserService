using UserService.Models;

namespace UserService.Repositories;

public interface IUserRepository
{
    
    Task<User?> Create(User user);
    Task<User?> GetById(int id);
    Task<User?> GetByEmail(string email);
    Task<List<User>> GetAll();
    Task<UserDTO?> Update(UserDTO userDto);
    Task<bool> Delete(int id);
}