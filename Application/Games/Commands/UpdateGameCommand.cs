using Domain;
using FluentValidation;
using Infrastructure;
using MediatR;
using Application.Exceptions;
using Microsoft.EntityFrameworkCore;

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

    public class UpdateGameCommandValidator : AbstractValidator<UpdateGameCommand>
    {
        public UpdateGameCommandValidator()
        {
            RuleFor(g => g).Must(g => g.HomeClubScore is not null || g.AwayClubScore is not null || g.DateTime is not null || g.Attendance is not null || g.ArenaId is not null).WithMessage("At least one property must be provided.");
            RuleFor(g => g.Id).GreaterThan(0).WithMessage("Id must be greater than zero.");
            RuleFor(g => g.HomeClubScore).GreaterThanOrEqualTo(0).WithMessage("HomeClubScore cannot be negative.").When(g => g.HomeClubScore is not null);
            RuleFor(g => g.AwayClubScore).GreaterThanOrEqualTo(0).WithMessage("AwayClubScore cannot be negative.").When(g => g.AwayClubScore is not null);
            RuleFor(g => g).Must(g => g.HomeClubScore != g.AwayClubScore).WithMessage("HomeClubScore and AwayClubScore cannot be equal").When(g => g.HomeClubScore is not null && g.AwayClubScore is not null);
            RuleFor(g => g.DateTime).Must(g => g < DateTime.Now).WithMessage("DateTime must be in the past.").When(g => g.DateTime is not null);
            RuleFor(g => g.Attendance).GreaterThanOrEqualTo(0).WithMessage("Attendance cannot be negative.").When(g => g.Attendance is not null);
            RuleFor(g => g.ArenaId).GreaterThan(0).WithMessage("ArenaId must be greater than zero.").When(g => g.ArenaId is not null);
        }
    }

    public class UpdateGameCommandHandler : IRequestHandler<UpdateGameCommand>
    {
        private readonly BasketballContext context;
        private readonly IValidator<UpdateGameCommand> validator;
        public UpdateGameCommandHandler(BasketballContext context, IValidator<UpdateGameCommand> validator)
        {
            this.context = context;
            this.validator = validator;
        }
        public async Task Handle(UpdateGameCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken); 


            var game = await context.Game.FindAsync([request.Id], cancellationToken);
            if (game is null)
                throw new GameNotFoundException(request.Id);


            Arena? arena = null;

            if(request.ArenaId is not null)
            {
                arena = await context.Arena.FindAsync([request.ArenaId], cancellationToken);
                if (arena is null)
                    throw new ArenaNotFoundException(request.ArenaId.Value);

                if (request.Attendance is null && game.Attendance > arena.Capacity)
                    throw new ConflictException("Attendance cannot exceed arena capacity.");
            }

            if(request.Attendance is not null)
            {
                if(arena is null)
                {
                    int capacity = await context.Arena.Where(a => a.Id == game.ArenaId).Select(a => a.Capacity).SingleAsync(cancellationToken);
                    if (request.Attendance > capacity)
                        throw new ConflictException("Attendance cannot exceed arena capacity.");
                }
                else
                {
                    if (request.Attendance > arena.Capacity)
                        throw new ConflictException("Attendance cannot exceed arena capacity.");
                }
            }

            if(request.DateTime is not null)
            {
                var season = await context.Season.FindAsync([game.SeasonId], cancellationToken);
                if (season is null)
                    throw new SeasonNotFoundException(game.SeasonId);

                String[] seasonPeriodParsed = season.Period.Split("/");
                String gameYear = request.DateTime!.Value.Year.ToString();
                if (!seasonPeriodParsed.Contains(gameYear))
                throw new ConflictException("DateTime of the game does not belong to the season.");
            }

            bool scoreStatusBefore = game.HomeClubScore > game.AwayClubScore;

            game.DateTime = request.DateTime ?? game.DateTime;
            game.Attendance = request.Attendance ?? game.Attendance;
            game.ArenaId = request.ArenaId ?? game.ArenaId;
            game.HomeClubScore = request.HomeClubScore ?? game.HomeClubScore;
            game.AwayClubScore = request.AwayClubScore ?? game.AwayClubScore;


            if (game.HomeClubScore == game.AwayClubScore)
                throw new ConflictException("HomeClubScore and AwayClubScore cannot be equal.");

            bool scoreStatusAfter = game.HomeClubScore > game.AwayClubScore;

            if (scoreStatusAfter != scoreStatusBefore)
            {
                var participationHomeClub = await context.Participation.FindAsync([game.SeasonId, game.HomeClubId], cancellationToken);
                var participationAwayClub = await context.Participation.FindAsync([game.SeasonId, game.AwayClubId], cancellationToken);

                if (participationHomeClub is null)
                    throw new ParticipationNotFoundException(game.SeasonId, game.HomeClubId);

                if (participationAwayClub is null)
                    throw new ParticipationNotFoundException(game.SeasonId, game.AwayClubId);

                if (scoreStatusBefore && !scoreStatusAfter)
                {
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
            }

            


            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
