using BusinessLogic.Interfaces;
using DataAccess.Data;
using DataAccess.Data.Entities;
using DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services;

public class BuildingService : IBuildingService
{
    private readonly ApplicationDbContext _context;
    private readonly BuildingRepository _buildingRepository;

    public BuildingService(ApplicationDbContext context, BuildingRepository buildingRepository)
    {
        _context = context;
        _buildingRepository = buildingRepository;
    }

    public async Task<Building?> GetBuildingByIdAsync(int buildingId)
    {
        return await _context.Buildings.FindAsync(buildingId);
    }

    public async Task<IEnumerable<Building>> GetTownBuildingsAsync(int townId)
    {
        return await _buildingRepository.GetTownBuildingsAsync(townId);
    }

    public async Task<Building?> CreateBuildingAsync(int cellId, DataAccess.Enum.BuildingType buildingType)
    {
        return await _buildingRepository.CreateBuildingAsync(cellId, buildingType);
    }

    public async Task<bool> UpgradeBuildingAsync(int buildingId)
    {
        return await _buildingRepository.UpgradeBuildingAsync(buildingId);
    }

    public async Task DeleteBuildingAsync(int buildingId)
    {
        var building = await _context.Buildings.FindAsync(buildingId);
        if (building != null)
        {
            _context.Buildings.Remove(building);
            await _context.SaveChangesAsync();
        }
    }
}
