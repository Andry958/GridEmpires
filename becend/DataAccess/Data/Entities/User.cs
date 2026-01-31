using Microsoft.AspNetCore.Identity;

namespace DataAccess.Data.Entities;

public class User : IdentityUser<int>
{
    // Id, UserName, Email, PasswordHash наслідуються від IdentityUser
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastLoginAt { get; set; } = DateTime.UtcNow;
    
    // Зв'язок з грою
    public int? GameId { get; set; }
    public Game? Game { get; set; }
    
    // Ресурси гравця
    public int Gold { get; set; } = 100;
    public int Food { get; set; } = 50;
    public int Workers { get; set; } = 10;  // Робочі одиниці
    public int Science { get; set; } = 0;
    public int Happiness { get; set; } = 100;
    public int Influence { get; set; } = 0;
    
    // Прогрес гравця
    public int Level { get; set; } = 1;
    public int Experience { get; set; } = 0;
    public int TotalScore { get; set; } = 0;
    
    // Навігаційні властивості
    public ICollection<Town> Towns { get; set; } = new List<Town>();
    public ICollection<UserTechnology> Technologies { get; set; } = new List<UserTechnology>();
    public ICollection<UserQuest> Quests { get; set; } = new List<UserQuest>();
    public ICollection<UserAchievement> Achievements { get; set; } = new List<UserAchievement>();
    public ICollection<ResourceTransaction> Transactions { get; set; } = new List<ResourceTransaction>();
}
