using BusinessLogic.Interfaces;
using BusinessLogic.Services;
using DataAccess.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GridEmpires_Becend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : ControllerBase
    {
        private readonly IGameService gameService;
        private readonly IUserService userService;

        public GameController(IGameService gameService, IUserService userService)
        {
            this.gameService = gameService;
            this.userService = userService;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateGame(string nameGame)
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var game = await gameService.CreateGameAsync(userId, nameGame);
            
            return Ok(new 
            { 
                gameId = game.Id, 
                name = game.Name, 
                difficulty = game.Difficulty,
                currentTurn = game.CurrentTurn,
                status = game.Status.ToString(),
                message = "Гру успішно створено" 
            });
        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetUsers(int gameId)
        {
            var users = await gameService.GetUsersInGame(gameId);

            var result = users.Select(u => new
            {
                id = u.Id,
                userName = u.UserName,
                email = u.Email,
                level = u.Level,
                gold = u.Gold,
                food = u.Food,
                science = u.Science,
                totalScore = u.TotalScore
            });

            return Ok(result);
        }
    }
}
