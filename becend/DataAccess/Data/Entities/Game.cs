namespace DataAccess.Data.Entities;

public class Game
{
    public int Id { get; set; }
    public string Name { get; set; } = "Нова гра";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastPlayedAt { get; set; } = DateTime.UtcNow;
    
    // Статус гри
    public GameStatus Status { get; set; } = GameStatus.Active;
    
    // Ігровий час
    public int CurrentTurn { get; set; } = 0;  // Поточний хід/день
    public int GameSpeed { get; set; } = 1;  // Швидкість гри (1-10)
    
    // Налаштування світу
    public int WorldSize { get; set; } = 100;  // Розмір карти світу
    public string Difficulty { get; set; } = "Normal";  // Easy, Normal, Hard
    
    // Ігрові правила
    public bool IsPvPEnabled { get; set; } = false;  // Поки що одиночна гра
    public bool IsTradeEnabled { get; set; } = true;
    public bool IsResearchEnabled { get; set; } = true;
    
    // Навігаційні властивості
    public ICollection<User> Players { get; set; } = new List<User>();
    public ICollection<GameEvent> Events { get; set; } = new List<GameEvent>();
}

public enum GameStatus
{
    Active = 1,      // Активна гра
    Paused = 2,      // На паузі
    Completed = 3,   // Завершена
    Abandoned = 4    // Покинута
}
