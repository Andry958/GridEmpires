using DataAccess.Data;
using DataAccess.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class TownRepository : Repository<Town>
{
    public TownRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// Отримати місто з усіма клітинками та будівлями
    /// </summary>
    public async Task<Town?> GetTownWithCellsAndBuildingsAsync(int townId)
    {
        return await _dbSet
            .Include(t => t.Cells)
            .ThenInclude(c => c.Building)
            .FirstOrDefaultAsync(t => t.Id == townId);
    }

    /// <summary>
    /// Отримати всі міста користувача
    /// </summary>
    public async Task<IEnumerable<Town>> GetUserTownsAsync(int userId)
    {
        return await _dbSet
            .Where(t => t.UserId == userId)
            .Include(t => t.Cells)
            .ThenInclude(c => c.Building)
            .ToListAsync();
    }

    /// <summary>
    /// Створити нове місто з сіткою 5x5 та столицею в центрі (2,2)
    /// </summary>
    public async Task<Town> CreateTownWithGridAsync(Town town)
    {
        // Додаємо місто
        await _dbSet.AddAsync(town);
        await _context.SaveChangesAsync();

        // Створюємо сітку 5x5
        var cells = new List<Cell>();
        for (int x = 0; x < 5; x++)
        {
            for (int y = 0; y < 5; y++)
            {
                cells.Add(new Cell
                {
                    TownId = town.Id,
                    X = x,
                    Y = y,
                    BuildingId = null
                });
            }
        }

        // Додаємо клітинки
        _context.Cells.AddRange(cells);
        await _context.SaveChangesAsync();

        // Створюємо столицю в центрі (2,2)
        var capitalBuilding = new Building
        {
            Name = "Столиця",
            Type = Enum.BuildingType.Capital,
            Level = 1
        };
        capitalBuilding.CalculateProduction();
        
        _context.Buildings.Add(capitalBuilding);
        await _context.SaveChangesAsync();

        // Прив'язуємо столицю до центральної клітинки
        var centerCell = cells.First(c => c.X == 2 && c.Y == 2);
        centerCell.BuildingId = capitalBuilding.Id;
        await _context.SaveChangesAsync();

        return town;
    }

    /// <summary>
    /// Оновити виробництво ресурсів міста
    /// </summary>
    public async Task UpdateTownProductionAsync(int townId)
    {
        var town = await GetTownWithCellsAndBuildingsAsync(townId);
        if (town == null) return;

        // Підраховуємо виробництво
        town.FoodProduction = town.Cells
            .Where(c => c.Building != null)
            .Sum(c => c.Building!.FoodProduction);

        town.WorkersProduction = town.Cells
            .Where(c => c.Building != null)
            .Sum(c => c.Building!.WorkersProduction);

        town.LastUpdateAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }
}
