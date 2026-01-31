using DataAccess.Data.Entities;

namespace BusinessLogic.Interfaces;

public interface IResourceService
{
    Task<bool> AddResourceAsync(int userId, string resourceName, int amount, string reason);
    Task<bool> SpendResourceAsync(int userId, string resourceName, int amount, string reason);
    Task<bool> HasEnoughResourcesAsync(int userId, Dictionary<string, int> requirements);
    Task ProcessProductionAsync(int userId);
    Task<IEnumerable<ResourceTransaction>> GetTransactionHistoryAsync(int userId, int limit = 50);
}
