namespace DataAccess.Data.Entities;

/// <summary>
/// Досягнення в грі
/// </summary>
public class Achievement
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string IconUrl { get; set; } = string.Empty;
    
    public AchievementCategory Category { get; set; }
    public int Points { get; set; } = 10;  // Очки за досягнення
    
    // Умови отримання
    public string Requirement { get; set; } = string.Empty;  // "Побудувати 100 будівель"
    public int RequiredValue { get; set; }
    
    public bool IsSecret { get; set; } = false;  // Секретне досягнення
    public bool IsActive { get; set; } = true;
}

public enum AchievementCategory
{
    Builder = 1,      // За будівництво
    Researcher = 2,   // За дослідження
    Farmer = 3,       // За виробництво їжі
    Producer = 4,     // За виробництво
    Warrior = 5,      // За військові дії (майбутнє)
    Explorer = 6,     // За дослідження світу
    Master = 7        // Майстер гри
}

/// <summary>
/// Отримані досягнення користувача
/// </summary>
public class UserAchievement
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int AchievementId { get; set; }
    
    public int Progress { get; set; } = 0;
    public bool IsUnlocked { get; set; } = false;
    
    public DateTime? UnlockedAt { get; set; }
    
    // Навігаційні властивості
    public User User { get; set; } = null!;
    public Achievement Achievement { get; set; } = null!;
}
