namespace BusinessLogic.Interfaces;

public interface IGameProgressionService
{
    Task AddExperienceAsync(int userId, int experience, string reason);
    Task CheckAchievementsAsync(int userId);
    Task LogEventAsync(int? gameId, int? userId, string eventType, string description, int? townId = null);
    Task UpdateQuestProgressAsync(int userId, string questObjective, int progress);
}
