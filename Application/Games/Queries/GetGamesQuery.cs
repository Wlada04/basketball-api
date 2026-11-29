using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Games.Queries
{
    public class GetGamesQuery : IRequest<List<GameDto>>
    {

    }

    public class GetGamesQueryHandler : IRequestHandler<GetGamesQuery, List<GameDto>>
    {
        private readonly BasketballContext context;
        public GetGamesQueryHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task<List<GameDto>> Handle(GetGamesQuery request, CancellationToken cancellationToken)
        {
            var games = await context.Game.Select(g => new GameDto(
                g.Id, g.HomeClubScore, g.AwayClubScore, g.DateTime, g.Attendance, g.HomeClubId, g.AwayClubId, g.ArenaId, g.SeasonId
            )).ToListAsync(cancellationToken);

            return games;
        }
    }
}
