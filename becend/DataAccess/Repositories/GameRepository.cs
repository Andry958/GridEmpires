using DataAccess.Data;
using DataAccess.Data.Entities;
using Microsoft.EntityFrameworkCore;
namespace DataAccess.Repositories;

public class GameRepository : Repository<Game>
{
    private readonly ApplicationDbContext ctx;
    public GameRepository(ApplicationDbContext context) : base(context)
    {
        ctx = context;
    }
    public async Task<List<User>> GetUsers(int gameId)
    {
        var game = await _context.Games
        .Include(g => g.Players)
        .FirstOrDefaultAsync(g => g.Id == gameId);

        if (game == null)
            throw new Exception($"Game with id {gameId} not found");

        return game.Players.ToList();
    }

    /// <summary>
    /// Створити нову гру
    /// </summary>
    public async Task<Game> CreateNewGameAsync(
    int userId,
    string gameName,
    string difficulty = "Normal")
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            throw new Exception($"User with id {userId} not found");

        var game = new Game
        {
            Name = gameName,
            Difficulty = difficulty,
            Status = GameStatus.Active,
            CreatedAt = DateTime.UtcNow,
            LastPlayedAt = DateTime.UtcNow,
            Players = new List<User> { user }
        };

        await _dbSet.AddAsync(game);
        await _context.SaveChangesAsync();

        return game;
    }

    /// <summary>
    /// Отримати активні ігри
    /// </summary>
    public async Task<IEnumerable<Game>> GetActiveGamesAsync()
    {
        return await _dbSet
            .Where(g => g.Status == GameStatus.Active)
            .Include(g => g.Players)
            .OrderByDescending(g => g.LastPlayedAt)
            .ToListAsync();
    }

    /// <summary>
    /// Оновити час останньої гри
    /// </summary>
    public async Task UpdateLastPlayedAsync(int gameId)
    {
        var game = await GetByIdAsync(gameId);
        if (game != null)
        {
            game.LastPlayedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Просунути гру на наступний хід
    /// </summary>
    public async Task AdvanceTurnAsync(int gameId)
    {
        var game = await GetByIdAsync(gameId);
        if (game != null)
        {
            game.CurrentTurn++;
            game.LastPlayedAt = DateTime.UtcNow;
            
            // Створюємо подію про новий хід
            _context.GameEvents.Add(new GameEvent
            {
                GameId = gameId,
                EventType = "TurnAdvanced",
                Description = $"Розпочато хід #{game.CurrentTurn}",
                GameTurn = game.CurrentTurn
            });
            
            await _context.SaveChangesAsync();
        }
    }
}
