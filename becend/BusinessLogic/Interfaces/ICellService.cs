using DataAccess.Data.Entities;

namespace BusinessLogic.Interfaces;

public interface ICellService
{
    Task<Cell?> GetCellByIdAsync(int cellId);
    Task<IEnumerable<Cell>> GetTownCellsAsync(int townId);
    Task<Cell?> GetCellByCoordinatesAsync(int townId, int x, int y);
    Task UpdateCellAsync(Cell cell);
}
