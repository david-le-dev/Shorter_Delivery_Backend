using ShorterDelivery.Api.Models;
namespace ShorterDelivery.Api.Repositories;



public interface IPackageRepository
{
    Task<List<PackageItem>> GetAllAsync();
    Task<PackageItem?> GetById(string id);
    Task CreateAsync (PackageItem packageItem);

    Task UpdateAsync (PackageItem packageItem);
    Task DeleteAsync(string id);
}
