using DataAccess.Data.Entities;

namespace BusinessLogic.Interfaces;

public interface IGameEventService
{
    Task<GameEvent?> GetEventByIdAsync(int eventId);
    Task<IEnumerable<GameEvent>> GetGameEventsAsync(int gameId, int limit = 50);
    Task<IEnumerable<GameEvent>> GetUserEventsAsync(int userId, int limit = 50);
    Task<GameEvent> CreateEventAsync(GameEvent gameEvent);
    Task DeleteEventAsync(int eventId);
}
