using Domain;
using Infrastructure;
using MediatR;

namespace Application.Games.Commands
{
    public class UpdateGameCommand : IRequest
    {
        public int Id { get; set; }
        public int? HomeClubScore { get; set; }
        public int? AwayClubScore { get; set; }
        public DateTime? DateTime { get; set; }
        public int? Attendance { get; set; }
        public int? ArenaId { get; set; }
    }

    public class UpdateGameCommandHandler : IRequestHandler<UpdateGameCommand>
    {
        private readonly BasketballContext context;
        public UpdateGameCommandHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task Handle(UpdateGameCommand request, CancellationToken cancellationToken)
        {
            var game = await context.Game.FindAsync([request.Id], cancellationToken);

            bool scoreStatusBefore;

            if (game.HomeClubScore > game.AwayClubScore)
                scoreStatusBefore = true;
            else
                scoreStatusBefore = false;

            game.DateTime = request.DateTime ?? game.DateTime;
            game.Attendance = request.Attendance ?? game.Attendance;
            game.ArenaId = request.ArenaId ?? game.ArenaId;
            game.HomeClubScore = request.HomeClubScore ?? game.HomeClubScore;
            game.AwayClubScore = request.AwayClubScore ?? game.AwayClubScore;

            bool scoreStatusAfter;

            if (game.HomeClubScore > game.AwayClubScore)
                scoreStatusAfter = true;
            else
                scoreStatusAfter = false;

            Participation participationHomeClub = null;
            Participation participationAwayClub = null;

            if (scoreStatusAfter != scoreStatusBefore)
            {
                participationHomeClub = await context.Participation.FindAsync([game.SeasonId, game.HomeClubId], cancellationToken);
                participationAwayClub = await context.Participation.FindAsync([game.SeasonId, game.AwayClubId], cancellationToken);
            }

            if (scoreStatusBefore && !scoreStatusAfter) {
                participationHomeClub.Wins--;
                participationHomeClub.Losses++;
                participationAwayClub.Wins++;
                participationAwayClub.Losses--;
            }

            if (!scoreStatusBefore && scoreStatusAfter)
            {
                participationHomeClub.Wins++;
                participationHomeClub.Losses--;
                participationAwayClub.Wins--;
                participationAwayClub.Losses++;
            }


            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
