using UserService.Models;

namespace UserService.Repositories;

public interface IUserRepository
{
    
    Task<User?> Create(User user);
    Task<User?> GetById(int id);
    Task<User?> GetByEmail(string email);
    Task<List<User>> GetAll();
    Task<User?> Update(User user);
    Task<bool> Delete(int id);
}