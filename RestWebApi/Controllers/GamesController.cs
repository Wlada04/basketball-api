using Application.Games.Commands;
using Application.Games.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace RestWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GamesController : ControllerBase
    {
        private readonly ISender sender;
        public GamesController(ISender sender)
        {
            this.sender = sender;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateGame([FromBody] CreateGameCommand command, CancellationToken cancellationToken)
        {
            var result = await sender.Send(command, cancellationToken);
            return Created($"/api/games/{result}", result);
        }

        [Authorize(Roles = "Admin,Reader")]
        [HttpGet]
        public async Task<IActionResult> GetGames([FromQuery] GetGamesQuery query,CancellationToken cancellationToken)
        {
            var result = await sender.Send(query, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin,Reader")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetGameById([FromRoute] int id, CancellationToken cancellationToken)
        {
            GetGameByIdQuery query = new GetGameByIdQuery
            {
                Id = id
            };

            var result = await sender.Send(query, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{id:int}")]
        public async Task<IActionResult> UpdateGame([FromRoute] int id, [FromBody] UpdateGameCommand command, CancellationToken cancellationToken)
        {
            command.Id = id;

            await sender.Send(command, cancellationToken);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteGame([FromRoute] int id, CancellationToken cancellationToken)
        {
            DeleteGameCommand command = new DeleteGameCommand
            {
                Id = id
            };

            await sender.Send(command, cancellationToken);
            return NoContent();
        }
    }
}
