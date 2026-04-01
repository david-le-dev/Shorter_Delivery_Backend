using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ShorterDelivery.Api.Models;

public enum UserRole
{
    Manager = 0,
    Courier = 1
}
public class User
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id {get; set;} = string.Empty;
    public string Name {get; set;} = string.Empty;
    public string Email {get; set;} = string.Empty;
    public string PasswordHash {get; set;} = string.Empty;
    public UserRole Role {get; set;}
    public string? Area {get; set;}
    public string? ResetCodeHash { get; set; }
    public DateTime? ResetCodeExpiresAtUtc { get; set; }
    public int ResetCodeAttempts { get; set; } = 0;
    public DateTime? ResetCodeLastSentAtUtc { get; set; }
    public DateTime CreateAtUtc {get;set;} = DateTime.UtcNow;

}