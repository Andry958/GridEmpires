using DataAccess.Data.Entities;

namespace BusinessLogic.Interfaces;

public interface ITechnologyService
{
    Task<Technology?> GetTechnologyByIdAsync(int techId);
    Task<IEnumerable<Technology>> GetAllTechnologiesAsync();
    Task<IEnumerable<UserTechnology>> GetUserTechnologiesAsync(int userId);
    Task<UserTechnology?> StartResearchAsync(int userId, int technologyId);
    Task<bool> CompleteTechnologyAsync(int userId, int technologyId);
}
