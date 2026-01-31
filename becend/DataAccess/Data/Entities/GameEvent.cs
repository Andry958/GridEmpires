namespace DataAccess.Data.Entities;

/// <summary>
/// Події в грі (наприклад, "Побудовано ферму", "Досягнуто 100 населення")
/// </summary>
public class GameEvent
{
    public int Id { get; set; }
    public int GameId { get; set; }
    public int? UserId { get; set; }
    public int? TownId { get; set; }
    
    public string EventType { get; set; } = string.Empty;  // BuildingCreated, LevelUp, Achievement тощо
    public string Description { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;  // JSON з додатковими даними
    
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
    public int GameTurn { get; set; }  // На якому ході сталася подія
    
    // Навігаційні властивості
    public Game Game { get; set; } = null!;
    public User? User { get; set; }
    public Town? Town { get; set; }
}
