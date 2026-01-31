using DataAccess.Data.Entities;

namespace BusinessLogic.Interfaces;

public interface IGameService
{
    Task<Game?> GetGameByIdAsync(int gameId);
    Task<IEnumerable<Game>> GetActiveGamesAsync();
    Task<Game> CreateGameAsync(int userId, string gameName, string difficulty = "Normal");
    Task UpdateGameAsync(Game game);
    Task<bool> AdvanceTurnAsync(int gameId);
    Task DeleteGameAsync(int gameId);
    Task<List<User>> GetUsersInGame(int gameId);
}
