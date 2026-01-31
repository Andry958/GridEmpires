using BusinessLogic.Interfaces;
using DataAccess.Data;
using DataAccess.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services;

public class ResourceService : IResourceService
{
    private readonly ApplicationDbContext _context;

    public ResourceService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> AddResourceAsync(int userId, string resourceName, int amount, string reason)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return false;

        int balanceBefore = GetResourceValue(user, resourceName);
        
        SetResourceValue(user, resourceName, balanceBefore + amount);
        
        _context.ResourceTransactions.Add(new ResourceTransaction
        {
            UserId = userId,
            ResourceName = resourceName,
            Type = TransactionType.Earned,
            Amount = amount,
            BalanceBefore = balanceBefore,
            BalanceAfter = balanceBefore + amount,
            Reason = reason
        });

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SpendResourceAsync(int userId, string resourceName, int amount, string reason)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return false;

        int balanceBefore = GetResourceValue(user, resourceName);
        
        if (balanceBefore < amount)
            return false;

        SetResourceValue(user, resourceName, balanceBefore - amount);
        
        _context.ResourceTransactions.Add(new ResourceTransaction
        {
            UserId = userId,
            ResourceName = resourceName,
            Type = TransactionType.Spent,
            Amount = amount,
            BalanceBefore = balanceBefore,
            BalanceAfter = balanceBefore - amount,
            Reason = reason
        });

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> HasEnoughResourcesAsync(int userId, Dictionary<string, int> requirements)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return false;

        foreach (var requirement in requirements)
        {
            if (GetResourceValue(user, requirement.Key) < requirement.Value)
                return false;
        }

        return true;
    }

    public async Task ProcessProductionAsync(int userId)
    {
        var user = await _context.Users
            .Include(u => u.Towns)
            .ThenInclude(t => t.Cells)
            .ThenInclude(c => c.Building)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null) return;

        int totalFoodProduction = user.Towns.Sum(t => t.FoodProduction);
        int totalWorkersProduction = user.Towns.Sum(t => t.WorkersProduction);

        if (totalFoodProduction > 0)
            await AddResourceAsync(userId, "Food", totalFoodProduction, "Production per turn");
        
        if (totalWorkersProduction > 0)
            await AddResourceAsync(userId, "Workers", totalWorkersProduction, "Production per turn");

        int totalPopulation = user.Towns.Sum(t => t.Population);
        int foodConsumption = totalPopulation * 2;
        
        if (user.Food >= foodConsumption)
        {
            await SpendResourceAsync(userId, "Food", foodConsumption, "Population consumption");
        }
        else
        {
            int populationLoss = (foodConsumption - user.Food) / 2;
            foreach (var town in user.Towns)
            {
                town.Population = Math.Max(1, town.Population - populationLoss);
            }
        }
    }

    public async Task<IEnumerable<ResourceTransaction>> GetTransactionHistoryAsync(int userId, int limit = 50)
    {
        return await _context.ResourceTransactions
            .Where(rt => rt.UserId == userId)
            .OrderByDescending(rt => rt.CreatedAt)
            .Take(limit)
            .ToListAsync();
    }

    private int GetResourceValue(User user, string resourceName)
    {
        return resourceName switch
        {
            "Gold" => user.Gold,
            "Food" => user.Food,
            "Workers" => user.Workers,
            "Science" => user.Science,
            "Happiness" => user.Happiness,
            "Influence" => user.Influence,
            _ => 0
        };
    }

    private void SetResourceValue(User user, string resourceName, int value)
    {
        switch (resourceName)
        {
            case "Gold": user.Gold = value; break;
            case "Food": user.Food = value; break;
            case "Workers": user.Workers = value; break;
            case "Science": user.Science = value; break;
            case "Happiness": user.Happiness = value; break;
            case "Influence": user.Influence = value; break;
        }
    }
}
