using BusinessLogic.Interfaces;
using DataAccess.Data;
using DataAccess.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services;

public class AchievementService : IAchievementService
{
    private readonly ApplicationDbContext _context;

    public AchievementService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Achievement?> GetAchievementByIdAsync(int achievementId)
    {
        return await _context.Achievements.FindAsync(achievementId);
    }

    public async Task<IEnumerable<Achievement>> GetAllAchievementsAsync()
    {
        return await _context.Achievements
            .Where(a => a.IsActive)
            .ToListAsync();
    }

    public async Task<IEnumerable<UserAchievement>> GetUserAchievementsAsync(int userId)
    {
        return await _context.UserAchievements
            .Include(ua => ua.Achievement)
            .Where(ua => ua.UserId == userId)
            .ToListAsync();
    }

    public async Task<IEnumerable<UserAchievement>> GetUnlockedAchievementsAsync(int userId)
    {
        return await _context.UserAchievements
            .Include(ua => ua.Achievement)
            .Where(ua => ua.UserId == userId && ua.IsUnlocked)
            .ToListAsync();
    }

    public async Task<UserAchievement?> UnlockAchievementAsync(int userId, int achievementId)
    {
        var existing = await _context.UserAchievements
            .FirstOrDefaultAsync(ua => ua.UserId == userId && ua.AchievementId == achievementId);

        if (existing != null && existing.IsUnlocked)
            return existing;

        if (existing == null)
        {
            existing = new UserAchievement
            {
                UserId = userId,
                AchievementId = achievementId
            };
            _context.UserAchievements.Add(existing);
        }

        existing.IsUnlocked = true;
        existing.Progress = 100;
        existing.UnlockedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task UpdateProgressAsync(int userId, int achievementId, int progress)
    {
        var userAchievement = await _context.UserAchievements
            .FirstOrDefaultAsync(ua => ua.UserId == userId && ua.AchievementId == achievementId);

        if (userAchievement != null)
        {
            userAchievement.Progress = progress;
            await _context.SaveChangesAsync();
        }
    }
}
