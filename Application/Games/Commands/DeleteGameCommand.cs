using Infrastructure;
using MediatR;

namespace Application.Games.Commands
{
    public class DeleteGameCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteGameCommandHandler : IRequestHandler<DeleteGameCommand>
    {
        private readonly BasketballContext context;
        public DeleteGameCommandHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task Handle(DeleteGameCommand request, CancellationToken cancellationToken)
        {
            var game = await context.Game.FindAsync([request.Id], cancellationToken);

            var participationHomeClub = await context.Participation.FindAsync([game.SeasonId, game.HomeClubId], cancellationToken);
            var participationAwayClub = await context.Participation.FindAsync([game.SeasonId, game.AwayClubId], cancellationToken);

            if(game.HomeClubScore > game.AwayClubScore)
            {
                participationHomeClub.Wins--;
                participationAwayClub.Losses--;
            }

            if (game.HomeClubScore < game.AwayClubScore)
            {
                participationHomeClub.Losses--;
                participationAwayClub.Wins--;
            }

            context.Game.Remove(game);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
