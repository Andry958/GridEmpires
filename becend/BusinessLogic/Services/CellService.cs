using BusinessLogic.Interfaces;
using DataAccess.Data;
using DataAccess.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services;

public class CellService : ICellService
{
    private readonly ApplicationDbContext _context;

    public CellService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Cell?> GetCellByIdAsync(int cellId)
    {
        return await _context.Cells
            .Include(c => c.Building)
            .Include(c => c.Town)
            .FirstOrDefaultAsync(c => c.Id == cellId);
    }

    public async Task<IEnumerable<Cell>> GetTownCellsAsync(int townId)
    {
        return await _context.Cells
            .Include(c => c.Building)
            .Where(c => c.TownId == townId)
            .OrderBy(c => c.X)
            .ThenBy(c => c.Y)
            .ToListAsync();
    }

    public async Task<Cell?> GetCellByCoordinatesAsync(int townId, int x, int y)
    {
        return await _context.Cells
            .Include(c => c.Building)
            .FirstOrDefaultAsync(c => c.TownId == townId && c.X == x && c.Y == y);
    }

    public async Task UpdateCellAsync(Cell cell)
    {
        _context.Cells.Update(cell);
        await _context.SaveChangesAsync();
    }
}
