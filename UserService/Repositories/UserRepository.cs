using MongoDB.Driver;
using UserService.Models;

namespace UserService.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IMongoCollection<User> _users;
    private readonly ILogger<UserRepository> _logger;

    public UserRepository(ILogger<UserRepository> logger, IConfiguration configuration)
    {
        _logger = logger;

        var connectionString = configuration["MongoDb:ConnectionString"];
        var databaseName = configuration["MongoDb:DatabaseName"];

        _logger.LogInformation(
            "Connecting to database {DatabaseName}",
            databaseName
        );

        var client = new MongoClient(connectionString);
        var database = client.GetDatabase(databaseName);

        _users = database.GetCollection<User>("Users");
    }

    public async Task<List<User>> GetAll()
    {
        return await _users.Find(_ => true).ToListAsync();
    }

    public async Task<User?> GetById(int id)
    {
        return await _users.Find(user => user.Id == id).FirstOrDefaultAsync();
    }

    public async Task<User?> GetByEmail(string email)
    {
        return await _users.Find(user => user.Email == email).FirstOrDefaultAsync();
    }

    private static int _nextid = 1;
    public async Task<User?> Create(User user)
    {
        user.Id = _nextid++;
            User? existingUser = await GetByEmail(user.Email);

            if (existingUser != null)
            {
                return null;
            }

            await _users.InsertOneAsync(user);

            return user;
    }

    public async Task<User?> Update(User user)
    {
        var existingUser = await _users.Find(u => u.Id == user.Id).FirstOrDefaultAsync();

        if (existingUser == null)
        {
            return null;
        }

        existingUser.Name = user.Name;
        existingUser.Email = user.Email;
        existingUser.Telephone = user.Telephone;
        existingUser.Role = user.Role;

        await _users.ReplaceOneAsync(u => u.Id == existingUser.Id, existingUser);
        return existingUser;
    }

    public async Task<bool> Delete(int id)
    {
        var result = await _users.DeleteOneAsync( user => user.Id == id );

        return result.DeletedCount == 1;
    }
}