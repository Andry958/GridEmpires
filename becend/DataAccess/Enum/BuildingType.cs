namespace DataAccess.Enum;

public enum BuildingType
{
    None = 0,
    Capital = 1,      // Столиця (в центрі)
    Farm = 2,         // Ферма (дає 10 їжі)
    Factory = 3,      // Завод (дає 10 робочих одиниць)
    House = 4,        // Будинок (збільшує населення)
    Market = 5,       // Ринок (торгівля)
    Science = 6       // Наука (дослідження)
}
