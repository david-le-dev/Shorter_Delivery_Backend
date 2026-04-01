using MongoDB.Driver;
using ShorterDelivery.Api.Models;
using ShorterDelivery.Api.Repositories;
using ShorterDelivery.Api.Settings;

namespace ShorterDelivery.Api.Repositories;


public class PackagesRepository: IPackageRepository
{
    private readonly IMongoCollection<PackageItem> _packages;
    public PackagesRepository(IConfiguration config)
    {
        var mongo = config.GetSection("Mongo").Get<MongoSettings>() ?? new MongoSettings();
        var client = new MongoClient(mongo.ConnectionString);
        var db = client.GetDatabase(mongo.DatabaseName);
        _packages = db.GetCollection<PackageItem> ("Packages");
    }
    public async Task<List<PackageItem>> GetAllAsync() =>
        await _packages.Find(_ => true).ToListAsync();

    public async Task<PackageItem?> GetById(string id) =>
       await _packages.Find(p => p.id == id).FirstOrDefaultAsync();

    public async  Task CreateAsync(PackageItem package) =>
         await _packages.InsertOneAsync(package);

    public async Task UpdateAsync(PackageItem package) =>
      await _packages.ReplaceOneAsync(p =>p.id == package.id, package);

    public async Task DeleteAsync(string id) => 
     await  _packages.DeleteOneAsync(p => p.id == id);      
    
}