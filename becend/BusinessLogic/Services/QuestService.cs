using BusinessLogic.Interfaces;
using DataAccess.Data;
using DataAccess.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services;

public class QuestService : IQuestService
{
    private readonly ApplicationDbContext _context;

    public QuestService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Quest?> GetQuestByIdAsync(int questId)
    {
        return await _context.Quests.FindAsync(questId);
    }

    public async Task<IEnumerable<Quest>> GetAllQuestsAsync()
    {
        return await _context.Quests
            .Where(q => q.IsActive)
            .ToListAsync();
    }

    public async Task<IEnumerable<UserQuest>> GetUserQuestsAsync(int userId)
    {
        return await _context.UserQuests
            .Include(uq => uq.Quest)
            .Where(uq => uq.UserId == userId)
            .ToListAsync();
    }

    public async Task<IEnumerable<UserQuest>> GetActiveQuestsAsync(int userId)
    {
        return await _context.UserQuests
            .Include(uq => uq.Quest)
            .Where(uq => uq.UserId == userId && uq.IsActive && !uq.IsCompleted)
            .ToListAsync();
    }

    public async Task<UserQuest?> AcceptQuestAsync(int userId, int questId)
    {
        var existing = await _context.UserQuests
            .FirstOrDefaultAsync(uq => uq.UserId == userId && uq.QuestId == questId);

        if (existing != null)
            return existing;

        var userQuest = new UserQuest
        {
            UserId = userId,
            QuestId = questId,
            IsActive = true,
            AcceptedAt = DateTime.UtcNow
        };

        _context.UserQuests.Add(userQuest);
        await _context.SaveChangesAsync();
        return userQuest;
    }

    public async Task<bool> CompleteQuestAsync(int userId, int questId)
    {
        var userQuest = await _context.UserQuests
            .FirstOrDefaultAsync(uq => uq.UserId == userId && uq.QuestId == questId);

        if (userQuest == null)
            return false;

        userQuest.IsCompleted = true;
        userQuest.CompletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }
}
