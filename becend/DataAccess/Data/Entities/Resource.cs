namespace DataAccess.Data.Entities;

/// <summary>
/// Типи ресурсів у грі
/// </summary>
public class ResourceType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string IconUrl { get; set; } = string.Empty;
    public ResourceCategory Category { get; set; }
}

public enum ResourceCategory
{
    Basic = 1,      // Базові (Їжа, Дерево, Камінь)
    Advanced = 2,   // Просунуті (Метал, Інструменти)
    Luxury = 3,     // Розкішні (Срібло, Золото, Діаманти)
    Special = 4     // Спеціальні (Магічні кристали тощо)
}

/// <summary>
/// Історія транзакцій ресурсів
/// </summary>
public class ResourceTransaction
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string ResourceName { get; set; } = string.Empty;
    
    public TransactionType Type { get; set; }
    public int Amount { get; set; }
    public int BalanceBefore { get; set; }
    public int BalanceAfter { get; set; }
    
    public string Reason { get; set; } = string.Empty;  // "Building created", "Production", "Trade"
    public int? RelatedBuildingId { get; set; }
    public int? RelatedTownId { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Навігаційні властивості
    public User User { get; set; } = null!;
}

public enum TransactionType
{
    Earned = 1,     // Отримано
    Spent = 2,      // Витрачено
    Bonus = 3,      // Бонус
    Penalty = 4     // Штраф
}
