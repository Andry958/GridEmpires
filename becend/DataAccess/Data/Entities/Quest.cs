namespace DataAccess.Data.Entities;

/// <summary>
/// Завдання/Місії для гравця
/// </summary>
public class Quest
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public QuestType Type { get; set; }
    public QuestDifficulty Difficulty { get; set; }
    
    // Умови виконання
    public string Objective { get; set; } = string.Empty;  // "Побудувати 5 ферм", "Досягти 100 населення"
    public int TargetValue { get; set; }  // Цільове значення
    
    // Нагороди
    public int GoldReward { get; set; }
    public int ScienceReward { get; set; }
    public int ExperienceReward { get; set; }
    
    public bool IsRepeatable { get; set; } = false;
    public bool IsActive { get; set; } = true;
}

public enum QuestType
{
    Main = 1,        // Основна лінія квестів
    Side = 2,        // Побічні завдання
    Daily = 3,       // Щоденні завдання
    Tutorial = 4     // Навчальні
}

public enum QuestDifficulty
{
    Easy = 1,
    Medium = 2,
    Hard = 3,
    Epic = 4
}

/// <summary>
/// Прогрес квестів користувача
/// </summary>
public class UserQuest
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int QuestId { get; set; }
    
    public bool IsActive { get; set; } = true;
    public bool IsCompleted { get; set; } = false;
    public int Progress { get; set; } = 0;  // Поточний прогрес
    
    public DateTime AcceptedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }  // Для щоденних квестів
    
    // Навігаційні властивості
    public User User { get; set; } = null!;
    public Quest Quest { get; set; } = null!;
}
