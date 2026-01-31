using BusinessLogic.Interfaces;
using DataAccess.Data;
using DataAccess.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services;

public class TechnologyService : ITechnologyService
{
    private readonly ApplicationDbContext _context;

    public TechnologyService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Technology?> GetTechnologyByIdAsync(int techId)
    {
        return await _context.Technologies
            .Include(t => t.PrerequisiteTech)
            .FirstOrDefaultAsync(t => t.Id == techId);
    }

    public async Task<IEnumerable<Technology>> GetAllTechnologiesAsync()
    {
        return await _context.Technologies
            .Include(t => t.PrerequisiteTech)
            .ToListAsync();
    }

    public async Task<IEnumerable<UserTechnology>> GetUserTechnologiesAsync(int userId)
    {
        return await _context.UserTechnologies
            .Include(ut => ut.Technology)
            .Where(ut => ut.UserId == userId)
            .ToListAsync();
    }

    public async Task<UserTechnology?> StartResearchAsync(int userId, int technologyId)
    {
        var existing = await _context.UserTechnologies
            .FirstOrDefaultAsync(ut => ut.UserId == userId && ut.TechnologyId == technologyId);

        if (existing != null)
            return existing;

        var userTech = new UserTechnology
        {
            UserId = userId,
            TechnologyId = technologyId,
            IsResearching = true,
            StartedAt = DateTime.UtcNow
        };

        _context.UserTechnologies.Add(userTech);
        await _context.SaveChangesAsync();
        return userTech;
    }

    public async Task<bool> CompleteTechnologyAsync(int userId, int technologyId)
    {
        var userTech = await _context.UserTechnologies
            .FirstOrDefaultAsync(ut => ut.UserId == userId && ut.TechnologyId == technologyId);

        if (userTech == null)
            return false;

        userTech.IsCompleted = true;
        userTech.IsResearching = false;
        userTech.Progress = 100;
        userTech.CompletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }
}
