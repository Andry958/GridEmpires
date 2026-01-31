namespace DataAccess.Data.Entities;

/// <summary>
/// Технології/Дослідження для розвитку
/// </summary>
public class Technology
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;  // Agriculture, Industry, Military, Science
    
    // Вартість дослідження
    public int ScienceCost { get; set; }
    public int GoldCost { get; set; }
    public int RequiredTurns { get; set; }  // Скільки ходів потрібно
    
    // Бонуси від технології
    public int FoodBonus { get; set; } = 0;
    public int ProductionBonus { get; set; } = 0;
    public int GoldBonus { get; set; } = 0;
    
    // Що розблоковує
    public string UnlocksBuildingType { get; set; } = string.Empty;  // Який тип будівлі відкриває
    
    // Ієрархія технологій
    public int? PrerequisiteTechId { get; set; }
    public Technology? PrerequisiteTech { get; set; }
}

/// <summary>
/// Досліджені технології користувачем
/// </summary>
public class UserTechnology
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int TechnologyId { get; set; }
    
    public bool IsResearching { get; set; } = false;
    public bool IsCompleted { get; set; } = false;
    public int Progress { get; set; } = 0;  // 0-100%
    
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    
    // Навігаційні властивості
    public User User { get; set; } = null!;
    public Technology Technology { get; set; } = null!;
}
