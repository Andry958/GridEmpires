using DataAccess.Data;
using DataAccess.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class BuildingRepository : Repository<Building>
{
    public BuildingRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// Створити нову будівлю на клітинці
    /// </summary>
    public async Task<Building?> CreateBuildingAsync(int cellId, Enum.BuildingType buildingType)
    {
        var cell = await _context.Cells.FindAsync(cellId);
        if (cell == null || cell.BuildingId != null)
        {
            return null; // Клітинка не існує або вже зайнята
        }

        var building = new Building
        {
            Name = GetBuildingName(buildingType),
            Type = buildingType,
            Level = 1
        };
        
        building.CalculateProduction();
        
        await _dbSet.AddAsync(building);
        await _context.SaveChangesAsync();

        cell.BuildingId = building.Id;
        await _context.SaveChangesAsync();

        return building;
    }

    /// <summary>
    /// Покращити будівлю
    /// </summary>
    public async Task<bool> UpgradeBuildingAsync(int buildingId)
    {
        var building = await GetByIdAsync(buildingId);
        if (building == null) return false;

        building.Level++;
        building.LastUpgradedAt = DateTime.UtcNow;
        building.UpgradeCost = (int)(building.UpgradeCost * 1.5); // Збільшуємо вартість наступного покращення
        
        building.CalculateProduction();
        
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Отримати всі будівлі міста
    /// </summary>
    public async Task<IEnumerable<Building>> GetTownBuildingsAsync(int townId)
    {
        return await _context.Cells
            .Where(c => c.TownId == townId && c.BuildingId != null)
            .Select(c => c.Building!)
            .ToListAsync();
    }

    private string GetBuildingName(Enum.BuildingType type)
    {
        return type switch
        {
            Enum.BuildingType.Capital => "Столиця",
            Enum.BuildingType.Farm => "Ферма",
            Enum.BuildingType.Factory => "Завод",
            Enum.BuildingType.House => "Будинок",
            Enum.BuildingType.Market => "Ринок",
            Enum.BuildingType.Science => "Наукова лабораторія",
            _ => "Невідома будівля"
        };
    }
}
