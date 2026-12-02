using UserService.Models;

namespace UserService.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmail(string email);
    Task<User?> Add(User user);
    Task<User?> GetById(int id);
    Task<List<User>> GetAll();
    Task<User?> Update(User user);
    Task<bool> Delete(int id);
}