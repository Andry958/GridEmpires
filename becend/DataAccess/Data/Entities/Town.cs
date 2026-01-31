namespace DataAccess.Data.Entities;

public class Town
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int UserId { get; set; }
    
    // Розмір міста 5x5
    public int GridSize { get; set; } = 5;
    
    // Ресурси міста
    public int Population { get; set; } = 10;  // Початкове населення
    public int FoodProduction { get; set; } = 0;  // Їжа з ферм
    public int WorkersProduction { get; set; } = 0;  // Робочі з заводів
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastUpdateAt { get; set; } = DateTime.UtcNow;
    
    // Навігаційні властивості
    public User User { get; set; } = null!;
    public ICollection<Cell> Cells { get; set; } = new List<Cell>();
}
