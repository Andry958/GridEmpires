using BusinessLogic.Interfaces;
using DataAccess.Data;
using DataAccess.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services;

public class GameEventService : IGameEventService
{
    private readonly ApplicationDbContext _context;

    public GameEventService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<GameEvent?> GetEventByIdAsync(int eventId)
    {
        return await _context.GameEvents
            .Include(ge => ge.User)
            .Include(ge => ge.Town)
            .FirstOrDefaultAsync(ge => ge.Id == eventId);
    }

    public async Task<IEnumerable<GameEvent>> GetGameEventsAsync(int gameId, int limit = 50)
    {
        return await _context.GameEvents
            .Include(ge => ge.User)
            .Include(ge => ge.Town)
            .Where(ge => ge.GameId == gameId)
            .OrderByDescending(ge => ge.OccurredAt)
            .Take(limit)
            .ToListAsync();
    }

    public async Task<IEnumerable<GameEvent>> GetUserEventsAsync(int userId, int limit = 50)
    {
        return await _context.GameEvents
            .Include(ge => ge.Town)
            .Where(ge => ge.UserId == userId)
            .OrderByDescending(ge => ge.OccurredAt)
            .Take(limit)
            .ToListAsync();
    }

    public async Task<GameEvent> CreateEventAsync(GameEvent gameEvent)
    {
        _context.GameEvents.Add(gameEvent);
        await _context.SaveChangesAsync();
        return gameEvent;
    }

    public async Task DeleteEventAsync(int eventId)
    {
        var gameEvent = await _context.GameEvents.FindAsync(eventId);
        if (gameEvent != null)
        {
            _context.GameEvents.Remove(gameEvent);
            await _context.SaveChangesAsync();
        }
    }
}
