using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace UserService.Models;

public class User
{
    [BsonRepresentation(BsonType.String)]
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Telephone { get; set; }
    public Roles Role { get; set; }
}

public enum Roles
{
    Coach,
    Member
}