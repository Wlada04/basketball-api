using Application.Leagues.Commands;
using Application.Leagues.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace RestWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaguesController : ControllerBase
    {
        private readonly ISender sender;
        public LeaguesController(ISender sender)
        {
            this.sender = sender;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateLeague([FromBody] CreateLeagueCommand command, CancellationToken cancellationToken)
        {
            var result = await sender.Send(command, cancellationToken);
            return Created($"/api/leagues/{result}", result);
        }

        [Authorize(Roles = "Admin,Reader")]
        [HttpGet]
        public async Task<IActionResult> GetLeagues(CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetLeaguesQuery(), cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin,Reader")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetLeagueById([FromRoute] int id, CancellationToken cancellationToken)
        {
            GetLeagueByIdQuery query = new GetLeagueByIdQuery
            {
                Id = id
            };

            var result = await sender.Send(query, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{id:int}")]
        public async Task<IActionResult> UpdateLeague([FromRoute] int id, [FromBody] UpdateLeagueCommand command, CancellationToken cancellationToken)
        {
            command.Id = id;

            await sender.Send(command, cancellationToken);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteLeague([FromRoute] int id, CancellationToken cancellationToken)
        {
            DeleteLeagueCommand command = new DeleteLeagueCommand
            {
                Id = id
            };

            await sender.Send(command, cancellationToken);
            return NoContent();
        }
    }
}
