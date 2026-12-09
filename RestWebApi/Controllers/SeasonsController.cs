using Application.Seasons.Commands;
using Application.Seasons.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace RestWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeasonsController : ControllerBase
    {
        private readonly ISender sender;
        public SeasonsController(ISender sender)
        {
            this.sender = sender;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateSeason([FromBody] CreateSeasonCommand command, CancellationToken cancellationToken)
        {
            var result = await sender.Send(command, cancellationToken);
            return Created($"/api/seasons/{result}", result);
        }

        [Authorize(Roles = "Admin,Reader")]
        [HttpGet]
        public async Task<IActionResult> GetSeasons(CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetSeasonsQuery(), cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin,Reader")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetSeasonById([FromRoute] int id, CancellationToken cancellationToken)
        {
            GetSeasonByIdQuery query = new GetSeasonByIdQuery
            {
                Id = id
            };

            var result = await sender.Send(query, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteSeason([FromRoute] int id, CancellationToken cancellationToken)
        {
            DeleteSeasonCommand command = new DeleteSeasonCommand
            {
                Id = id
            };

            await sender.Send(command, cancellationToken);
            return NoContent();
        }
    }
}
