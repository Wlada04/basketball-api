using MediatR;
using Domain;
using Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Application.Games.Commands
{
    public class CreateGameCommand : IRequest<int>
    {
        public int HomeClubScore { get; set; }
        public int AwayClubScore { get; set; }
        public DateTime DateTime { get; set; }
        public int Attendance { get; set; }
        public int HomeClubId { get; set; }
        public int AwayClubId { get; set; }
        public int ArenaId { get; set; }
        public int SeasonId { get; set; }
    }

    public class CreateGameCommandHandler : IRequestHandler<CreateGameCommand, int>
    {
        private readonly BasketballContext context;
        public CreateGameCommandHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task<int> Handle(CreateGameCommand request, CancellationToken cancellationToken)
        {
            Game game = new Game
            {
                HomeClubScore = request.HomeClubScore,
                AwayClubScore = request.AwayClubScore,
                DateTime = request.DateTime,
                Attendance = request.Attendance,
                HomeClubId = request.HomeClubId,
                AwayClubId = request.AwayClubId,
                ArenaId = request.ArenaId,
                SeasonId = request.SeasonId
            };

            var participationHomeClub = await context.Participation.FindAsync([request.SeasonId, request.HomeClubId],cancellationToken);
            var participationAwayClub = await context.Participation.FindAsync([request.SeasonId, request.AwayClubId], cancellationToken);

            if (participationHomeClub is null)
            {
                participationHomeClub = new Participation
                {
                    SeasonId = request.SeasonId,
                    ClubId = request.HomeClubId,
                    Wins = 0,
                    Losses = 0,
                };
                context.Participation.Add(participationHomeClub);
            }

            if (participationAwayClub is null)
            {
                participationAwayClub = new Participation
                {
                    SeasonId = request.SeasonId,
                    ClubId = request.AwayClubId,
                    Wins = 0,
                    Losses = 0,
                };
                context.Participation.Add(participationAwayClub);
            }


            if (request.HomeClubScore > request.AwayClubScore)
            {
                participationHomeClub.Wins++;
                participationAwayClub.Losses++;
            }

            if (request.HomeClubScore < request.AwayClubScore)
            {
                participationHomeClub.Losses++;
                participationAwayClub.Wins++;
            }

            context.Game.Add(game);
            await context.SaveChangesAsync(cancellationToken);
            return game.Id;
        }
    }

}
