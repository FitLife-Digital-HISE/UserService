using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace UserService.Models;

public class UserDTO
{
    public UserDTO(int id, string name, string email, string telephone, User.Roles role)
    {
        Id = id;
        Name = name;
        Email = email;
        Telephone = telephone;
        Role = role;
    }
    
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Telephone { get; set; }
    public User.Roles Role { get; set; }
    
}