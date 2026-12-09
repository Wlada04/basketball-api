using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Arenas.Commands;
using Application.Arenas.Queries;
using Microsoft.AspNetCore.Authorization;


namespace RestWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArenasController : ControllerBase
    {
        private readonly ISender sender;
        public ArenasController(ISender sender)
        {
            this.sender = sender;
        }

        [Authorize(Roles ="Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateArena([FromBody] CreateArenaCommand command, CancellationToken cancellationToken)
        {
            var result = await sender.Send(command, cancellationToken);
            return Created($"/api/arenas/{result}", result);
        }

        [Authorize(Roles = "Admin,Reader")]
        [HttpGet]
        public async Task<IActionResult> GetArenas(CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetArenasQuery(), cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin,Reader")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetArenaById([FromRoute] int id, CancellationToken cancellationToken)
        {
            GetArenaByIdQuery query = new GetArenaByIdQuery
            {
                Id = id
            };

            var result = await sender.Send(query , cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{id:int}")]
        public async Task<IActionResult> UpdateArena([FromRoute] int id, [FromBody] UpdateArenaCommand command, CancellationToken cancellationToken)
        {
            command.Id = id;

            await sender.Send(command, cancellationToken);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteArena([FromRoute] int id, CancellationToken cancellationToken)
        {
            DeleteArenaCommand command = new DeleteArenaCommand
            {
                Id = id
            };

            await sender.Send(command, cancellationToken);
            return NoContent();
        }
    }
}
