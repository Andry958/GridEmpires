using BusinessLogic.Interfaces;
using DataAccess.Data;
using DataAccess.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services;

public class GameProgressionService : IGameProgressionService
{
    private readonly ApplicationDbContext _context;

    public GameProgressionService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddExperienceAsync(int userId, int experience, string reason)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return;

        user.Experience += experience;
        
        int newLevel = (user.Experience / 100) + 1;
        if (newLevel > user.Level)
        {
            user.Level = newLevel;
            user.Gold += 50 * newLevel;
            user.Science += 10 * newLevel;
            
            await LogEventAsync(user.GameId, userId, "LevelUp", 
                $"{user.UserName} досяг рівня {newLevel}!");
        }

        await _context.SaveChangesAsync();
    }

    public async Task CheckAchievementsAsync(int userId)
    {
        var user = await _context.Users
            .Include(u => u.Towns)
            .ThenInclude(t => t.Cells)
            .ThenInclude(c => c.Building)
            .Include(u => u.Achievements)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null) return;

        int totalBuildings = user.Towns.Sum(t => t.Cells.Count(c => c.BuildingId != null));
        await CheckAndUnlockAchievement(userId, "Builder", totalBuildings, 
            new[] { 5, 10, 25, 50, 100 });

        int totalPopulation = user.Towns.Sum(t => t.Population);
        await CheckAndUnlockAchievement(userId, "Ruler", totalPopulation,
            new[] { 50, 100, 500, 1000 });

        int totalFarms = user.Towns.Sum(t => 
            t.Cells.Count(c => c.Building != null && c.Building.Type == DataAccess.Enum.BuildingType.Farm));
        await CheckAndUnlockAchievement(userId, "Farmer", totalFarms,
            new[] { 5, 10, 20, 50 });

        await _context.SaveChangesAsync();
    }

    private async Task CheckAndUnlockAchievement(int userId, string prefix, int value, int[] milestones)
    {
        foreach (var milestone in milestones)
        {
            if (value >= milestone)
            {
                string achievementName = $"{prefix}_{milestone}";
                
                var existing = await _context.UserAchievements
                    .Include(ua => ua.Achievement)
                    .FirstOrDefaultAsync(ua => 
                        ua.UserId == userId && 
                        ua.Achievement.Name == achievementName);

                if (existing == null || !existing.IsUnlocked)
                {
                    var achievement = await _context.Achievements
                        .FirstOrDefaultAsync(a => a.Name == achievementName);

                    if (achievement != null)
                    {
                        if (existing == null)
                        {
                            _context.UserAchievements.Add(new UserAchievement
                            {
                                UserId = userId,
                                AchievementId = achievement.Id,
                                IsUnlocked = true,
                                UnlockedAt = DateTime.UtcNow
                            });
                        }
                        else
                        {
                            existing.IsUnlocked = true;
                            existing.UnlockedAt = DateTime.UtcNow;
                        }

                        await AddExperienceAsync(userId, achievement.Points * 10, 
                            $"Досягнення: {achievement.Name}");
                    }
                }
            }
        }
    }

    public async Task LogEventAsync(int? gameId, int? userId, string eventType, string description, int? townId = null)
    {
        if (!gameId.HasValue) return;

        var game = await _context.Games.FindAsync(gameId.Value);
        if (game == null) return;

        _context.GameEvents.Add(new GameEvent
        {
            GameId = gameId.Value,
            UserId = userId,
            TownId = townId,
            EventType = eventType,
            Description = description,
            GameTurn = game.CurrentTurn
        });

        await _context.SaveChangesAsync();
    }

    public async Task UpdateQuestProgressAsync(int userId, string questObjective, int progress)
    {
        var userQuests = await _context.UserQuests
            .Include(uq => uq.Quest)
            .Where(uq => uq.UserId == userId && uq.IsActive && !uq.IsCompleted)
            .Where(uq => uq.Quest.Objective == questObjective)
            .ToListAsync();

        foreach (var userQuest in userQuests)
        {
            userQuest.Progress = progress;

            if (progress >= userQuest.Quest.TargetValue)
            {
                userQuest.IsCompleted = true;
                userQuest.CompletedAt = DateTime.UtcNow;

                var user = await _context.Users.FindAsync(userId);
                if (user != null)
                {
                    user.Gold += userQuest.Quest.GoldReward;
                    user.Science += userQuest.Quest.ScienceReward;
                    await AddExperienceAsync(userId, userQuest.Quest.ExperienceReward, 
                        $"Квест: {userQuest.Quest.Name}");
                }
            }
        }

        await _context.SaveChangesAsync();
    }
}
