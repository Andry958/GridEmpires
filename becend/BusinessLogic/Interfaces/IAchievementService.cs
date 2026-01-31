using DataAccess.Data.Entities;

namespace BusinessLogic.Interfaces;

public interface IAchievementService
{
    Task<Achievement?> GetAchievementByIdAsync(int achievementId);
    Task<IEnumerable<Achievement>> GetAllAchievementsAsync();
    Task<IEnumerable<UserAchievement>> GetUserAchievementsAsync(int userId);
    Task<IEnumerable<UserAchievement>> GetUnlockedAchievementsAsync(int userId);
    Task<UserAchievement?> UnlockAchievementAsync(int userId, int achievementId);
    Task UpdateProgressAsync(int userId, int achievementId, int progress);
}
