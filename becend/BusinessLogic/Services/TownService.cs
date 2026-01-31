using BusinessLogic.Interfaces;
using DataAccess.Data;
using DataAccess.Data.Entities;
using DataAccess.Enum;
using DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services;

public class TownService : ITownService
{
    private readonly ApplicationDbContext _context;
    private readonly TownRepository _townRepository;

    public TownService(ApplicationDbContext context, TownRepository townRepository)
    {
        _context = context;
        _townRepository = townRepository;
    }
    public async Task<Town> CreateTownAsync(string name, int userId, int X, int Y)
    {
        var cells = new List<Cell>();

        cells.Add(new Cell
        {
            X = X,
            Y = Y,
            BuildingId = (int)BuildingType.Capital
        });
        var town = new Town
        {
            Name = name,
            UserId = userId,
            GridSize = 5,
            Population = 10,
            Cells = cells
        };
        return await _townRepository.CreateTownWithGridAsync(town);
    }

    public async Task<Town?> GetTownByIdAsync(int townId)
    {
        return await _townRepository.GetTownWithCellsAndBuildingsAsync(townId);
    }

    public async Task<IEnumerable<Town>> GetUserTownsAsync(int userId)
    {
        return await _townRepository.GetUserTownsAsync(userId);
    }

    public async Task<Town> CreateTownAsync(string name, int userId)
    {
        var town = new Town
        {
            Name = name,
            UserId = userId,
            GridSize = 5,
            Population = 10
        };

        return await _townRepository.CreateTownWithGridAsync(town);
    }

    public async Task UpdateTownAsync(Town town)
    {
        _context.Towns.Update(town);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteTownAsync(int townId)
    {
        var town = await _context.Towns.FindAsync(townId);
        if (town != null)
        {
            _context.Towns.Remove(town);
            await _context.SaveChangesAsync();
        }
    }
}
