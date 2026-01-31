using BusinessLogic.Interfaces;
using DataAccess.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GridEmpires_Becend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]  // Захищаємо всі endpoints
public class TownsController : ControllerBase
{
    private readonly ITownService _townService;
    private readonly IBuildingService _buildingService;

    public TownsController(ITownService townService, IBuildingService buildingService)
    {
        _townService = townService;
        _buildingService = buildingService;
    }

    /// <summary>
    /// Отримати всі міста користувача
    /// </summary>
    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<Town>>> GetUserTowns(int userId)
    {
        var towns = await _townService.GetUserTownsAsync(userId);
        return Ok(towns);
    }

    /// <summary>
    /// Отримати місто з деталями
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Town>> GetTown(int id)
    {
        var town = await _townService.GetTownByIdAsync(id);
        if (town == null)
            return NotFound();

        return Ok(town);
    }

    /// <summary>
    /// Створити нове місто (5x5 з столицею в центрі)
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Town>> CreateTown([FromBody] CreateTownRequest request)
    {
        var createdTown = await _townService.CreateTownAsync(request.Name, request.UserId);
        return CreatedAtAction(nameof(GetTown), new { id = createdTown.Id }, createdTown);
    }

    /// <summary>
    /// Побудувати будівлю на клітинці
    /// </summary>
    [HttpPost("{townId}/build")]
    public async Task<ActionResult<Building>> BuildBuilding(int townId, [FromBody] BuildBuildingRequest request)
    {
        var town = await _townService.GetTownByIdAsync(townId);
        if (town == null)
            return NotFound("Місто не знайдено");

        var cell = town.Cells.FirstOrDefault(c => c.X == request.X && c.Y == request.Y);
        if (cell == null)
            return NotFound("Клітинка не знайдена");

        if (cell.BuildingId != null)
            return BadRequest("На цій клітинці вже є будівля");

        var building = await _buildingService.CreateBuildingAsync(cell.Id, request.BuildingType);
        if (building == null)
            return BadRequest("Не вдалося створити будівлю");

        return Ok(building);
    }

    /// <summary>
    /// Покращити будівлю
    /// </summary>
    [HttpPut("buildings/{buildingId}/upgrade")]
    public async Task<ActionResult> UpgradeBuilding(int buildingId)
    {
        var result = await _buildingService.UpgradeBuildingAsync(buildingId);
        if (!result)
            return NotFound("Будівля не знайдена");

        return Ok(new { message = "Будівля покращена" });
    }

    /// <summary>
    /// Отримати статистику міста (виробництво, населення тощо)
    /// </summary>
    [HttpGet("{id}/stats")]
    public async Task<ActionResult<TownStats>> GetTownStats(int id)
    {
        var town = await _townService.GetTownByIdAsync(id);
        if (town == null)
            return NotFound();

        var buildings = town.Cells.Where(c => c.Building != null).Select(c => c.Building!).ToList();

        var stats = new TownStats
        {
            TownName = town.Name,
            Population = town.Population,
            FoodProduction = buildings.Sum(b => b.FoodProduction),
            WorkersProduction = buildings.Sum(b => b.WorkersProduction),
            TotalBuildings = buildings.Count,
            EmptyCells = town.Cells.Count(c => c.BuildingId == null),
            BuildingsByType = buildings.GroupBy(b => b.Type)
                .ToDictionary(g => g.Key.ToString(), g => g.Count())
        };

        return Ok(stats);
    }
}

// DTOs
public record CreateTownRequest(string Name, int UserId);
public record BuildBuildingRequest(int X, int Y, DataAccess.Enum.BuildingType BuildingType);
public record TownStats
{
    public string TownName { get; set; } = string.Empty;
    public int Population { get; set; }
    public int FoodProduction { get; set; }
    public int WorkersProduction { get; set; }
    public int TotalBuildings { get; set; }
    public int EmptyCells { get; set; }
    public Dictionary<string, int> BuildingsByType { get; set; } = new();
}
