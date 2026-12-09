using Application.Participations.Commands;
using Application.Participations.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace RestWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParticipationsController : ControllerBase
    {
        private readonly ISender sender;
        public ParticipationsController(ISender sender)
        {
            this.sender = sender;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateParticipation([FromBody] CreateParticipationCommand command, CancellationToken cancellationToken)
        {
            await sender.Send(command, cancellationToken);
            return Created($"/api/participations/{command.SeasonId}/{command.ClubId}", null);
        }

        [Authorize(Roles = "Admin,Reader")]
        [HttpGet]
        public async Task<IActionResult> GetParticipations(CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetParticipationsQuery(), cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin,Reader")]
        [HttpGet("{seasonId:int}/{clubId:int}")]
        public async Task<IActionResult> GetParticipationById([FromRoute] int seasonId, [FromRoute] int clubId, CancellationToken cancellationToken)
        {
            GetParticipationByIdQuery query = new GetParticipationByIdQuery
            {
                SeasonId = seasonId,
                ClubId = clubId
            };

            var result = await sender.Send(query, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{seasonId:int}/{clubId:int}")]
        public async Task<IActionResult> DeleteParticipation([FromRoute] int seasonId, [FromRoute] int clubId, CancellationToken cancellationToken)
        {
            DeleteParticipationCommand command = new DeleteParticipationCommand
            {
                SeasonId = seasonId,
                ClubId = clubId
            };

            await sender.Send(command, cancellationToken);
            return NoContent();
        }
    }
}
