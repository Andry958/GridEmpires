using DataAccess.Enum;

namespace DataAccess.Data.Entities;

public class Building
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public BuildingType Type { get; set; }
    public int Level { get; set; } = 1;
    
    // Виробництво ресурсів
    public int FoodProduction { get; set; } = 0;      // Їжа (Ферма = 10)
    public int WorkersProduction { get; set; } = 0;   // Робочі (Завод = 10)
    public int PopulationCapacity { get; set; } = 0;  // Місткість населення (Будинок)
    
    // Вартість будівництва та покращення
    public int BuildCost { get; set; } = 50;
    public int UpgradeCost { get; set; } = 100;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastUpgradedAt { get; set; }
    
    // Для майбутнього: HP будівлі (PvP)
    public int MaxHp { get; set; } = 100;
    public int CurrentHp { get; set; } = 100;
    public bool IsDestroyed { get; set; } = false;
    
    // Метод для розрахунку виробництва
    public void CalculateProduction()
    {
        switch (Type)
        {
            case BuildingType.Farm:
                FoodProduction = 10 * Level;
                break;
            case BuildingType.Factory:
                WorkersProduction = 10 * Level;
                break;
            case BuildingType.House:
                PopulationCapacity = 5 * Level;
                break;
            case BuildingType.Capital:
                // Столиця не виробляє ресурси
                break;
            default:
                break;
        }
    }
}
