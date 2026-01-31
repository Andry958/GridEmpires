using DataAccess.Data.Entities;

namespace BusinessLogic.Interfaces;

public interface IBuildingService
{
    Task<Building?> GetBuildingByIdAsync(int buildingId);
    Task<IEnumerable<Building>> GetTownBuildingsAsync(int townId);
    Task<Building?> CreateBuildingAsync(int cellId, DataAccess.Enum.BuildingType buildingType);
    Task<bool> UpgradeBuildingAsync(int buildingId);
    Task DeleteBuildingAsync(int buildingId);
}
