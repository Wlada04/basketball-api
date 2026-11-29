using Infrastructure;
using MediatR;

namespace Application.Games.Queries
{
    public class GetGameByIdQuery : IRequest<GameDto>
    {
        public int Id { get; set; }
    }

    public class GetGameByIdQueryHandler : IRequestHandler<GetGameByIdQuery, GameDto>
    {
        private readonly BasketballContext context;
        public GetGameByIdQueryHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task<GameDto> Handle(GetGameByIdQuery request, CancellationToken cancellationToken)
        {
            var game = await context.Game.FindAsync([request.Id], cancellationToken);
            GameDto gameDto = new GameDto(game.Id, game.HomeClubScore, game.AwayClubScore, game.DateTime, game.Attendance, game.HomeClubId, game.AwayClubId, game.ArenaId, game.SeasonId);
            return gameDto;
        }
    }
}
