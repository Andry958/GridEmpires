using BusinessLogic.Interfaces;
using DataAccess.Data;
using DataAccess.Data.Entities;
using DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services;

public class GameService : IGameService
{
    private readonly ApplicationDbContext _context;
    private readonly GameRepository _gameRepository;
    private readonly IUserService _userService;

    public GameService(ApplicationDbContext context, GameRepository gameRepository, IUserService userService)
    {
        _context = context;
        _gameRepository = gameRepository;
        _userService = userService;
    }

    public async Task<Game> CreateGameAsync(int userId,string gameName, string difficulty = "Normal")
    {
        return await _gameRepository.CreateNewGameAsync(userId ,gameName, difficulty);
    }
    public async Task<List<User>> GetUsersInGame(int gameId)
    {
        var users = await _gameRepository.GetUsers(gameId);

        return users;
    }

    public async Task<Game?> GetGameByIdAsync(int gameId)
    {
        return await _context.Games
            .Include(g => g.Players)
            .Include(g => g.Events)
            .FirstOrDefaultAsync(g => g.Id == gameId);
    }

    public async Task<IEnumerable<Game>> GetActiveGamesAsync()
    {
        return await _gameRepository.GetActiveGamesAsync();
    }


    public async Task UpdateGameAsync(Game game)
    {
        _context.Games.Update(game);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> AdvanceTurnAsync(int gameId)
    {
        await _gameRepository.AdvanceTurnAsync(gameId);
        return true;
    }

    public async Task DeleteGameAsync(int gameId)
    {
        var game = await _context.Games.FindAsync(gameId);
        if (game != null)
        {
            _context.Games.Remove(game);
            await _context.SaveChangesAsync();
        }
    }
}
