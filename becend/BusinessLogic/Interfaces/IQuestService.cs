using DataAccess.Data.Entities;

namespace BusinessLogic.Interfaces;

public interface IQuestService
{
    Task<Quest?> GetQuestByIdAsync(int questId);
    Task<IEnumerable<Quest>> GetAllQuestsAsync();
    Task<IEnumerable<UserQuest>> GetUserQuestsAsync(int userId);
    Task<IEnumerable<UserQuest>> GetActiveQuestsAsync(int userId);
    Task<UserQuest?> AcceptQuestAsync(int userId, int questId);
    Task<bool> CompleteQuestAsync(int userId, int questId);
}
