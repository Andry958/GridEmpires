using DataAccess.Data.Entities;

namespace BusinessLogic.Interfaces;

public interface ITownService
{
    Task<Town?> GetTownByIdAsync(int townId);
    Task<IEnumerable<Town>> GetUserTownsAsync(int userId);
    Task<Town> CreateTownAsync(string name, int userId);
    Task UpdateTownAsync(Town town);
    Task DeleteTownAsync(int townId);
    Task<Town> CreateTownAsync(string name, int userId, int X, int Y);
}
