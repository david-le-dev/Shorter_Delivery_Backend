using Microsoft.Extensions.Options;
using MongoDB.Driver;
using ShorterDelivery.Api.Models;
using ShorterDelivery.Api.Settings;


namespace ShorterDelivery.Api.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IMongoCollection<User> _user;
    public UserRepository(IConfiguration config)
    {
        var mongo = config.GetSection("Mongo").Get<MongoSettings>() ?? new MongoSettings();
        var client = new MongoClient(mongo.ConnectionString);
        var database = client.GetDatabase(mongo.DatabaseName);
        _user = database.GetCollection<User>(mongo.UsersCollection);
    }
    public async Task<User?> GetByEmailAsync(string email) => await _user.Find(u => u.Email == email.ToLower()).FirstOrDefaultAsync();
    public async Task<User?> GetByIdAsync(string id) => await _user.Find(u => u.Id == id).FirstOrDefaultAsync();
    public async Task CreateAsync(User user) => await _user.InsertOneAsync(user);
    public async Task UpdateAsync(User user) => await _user.ReplaceOneAsync(u => u.Id == user.Id, user);

}
