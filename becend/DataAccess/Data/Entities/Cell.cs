namespace DataAccess.Data.Entities;

public class Cell
{
    public int Id { get; set; }
    public int TownId { get; set; }
    
    // Координати в сітці 5x5 (0-4)
    public int X { get; set; }
    public int Y { get; set; }
    
    // Зв'язок з будівлею (nullable - може бути порожня клітинка)
    public int? BuildingId { get; set; }
    
    // Навігаційні властивості
    public Town Town { get; set; } = null!;
    public Building? Building { get; set; }
}
