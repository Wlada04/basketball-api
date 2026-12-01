using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Leagues.Commands;
using Application.Leagues.Queries;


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

        [HttpPost]
        public async Task<IActionResult> CreateLeague([FromBody] CreateLeagueCommand command, CancellationToken cancellationToken)
        {
            var result = await sender.Send(command, cancellationToken);
            return Created($"/api/leagues/{result}", result);
        }

        [HttpGet]
        public async Task<IActionResult> GetLeagues(CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetLeaguesQuery(), cancellationToken);
            return Ok(result);
        }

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

        [HttpPatch("{id:int}")]
        public async Task<IActionResult> UpdateLeague([FromRoute] int id, [FromBody] UpdateLeagueCommand command, CancellationToken cancellationToken)
        {
            command.Id = id;

            await sender.Send(command, cancellationToken);
            return NoContent();
        }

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
