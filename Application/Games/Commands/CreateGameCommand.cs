using MediatR;
using Domain;
using Infrastructure;
using FluentValidation;
using Application.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Application.Games.Commands
{
    public class CreateGameCommand : IRequest<int>
    {
        public int? HomeClubScore { get; set; }
        public int? AwayClubScore { get; set; }
        public DateTime? DateTime { get; set; }
        public int? Attendance { get; set; }
        public int? HomeClubId { get; set; }
        public int? AwayClubId { get; set; }
        public int? ArenaId { get; set; }
        public int? SeasonId { get; set; }
    }

    public class CreateGameCommandValidator : AbstractValidator<CreateGameCommand>
    {
        public CreateGameCommandValidator()
        {
            RuleFor(g => g.HomeClubScore).Cascade(CascadeMode.Stop).NotNull().WithMessage("HomeClubScore must be entered.").GreaterThanOrEqualTo(0).WithMessage("HomeClubScore cannot be negative.");
            RuleFor(g => g.AwayClubScore).Cascade(CascadeMode.Stop).NotNull().WithMessage("AwayClubScore must be entered.").GreaterThanOrEqualTo(0).WithMessage("AwayClubScore cannot be negative.");
            RuleFor(g => g).Must(g => g.HomeClubScore != g.AwayClubScore).WithMessage("HomeClubScore and AwayClubScore cannot be equal").When(g => g.HomeClubScore is not null && g.AwayClubScore is not null);
            RuleFor(g => g.DateTime).Cascade(CascadeMode.Stop).NotNull().WithMessage("DateTime must be entered").Must(g => g < DateTime.Now).WithMessage("DateTime must be in the past.");
            RuleFor(g => g.Attendance).Cascade(CascadeMode.Stop).NotNull().WithMessage("Attendance must be entered").GreaterThanOrEqualTo(0).WithMessage("Attendance cannot be negative.");
            RuleFor(g => g.HomeClubId).Cascade(CascadeMode.Stop).NotNull().WithMessage("HomeClubId must be entered").GreaterThan(0).WithMessage("HomeClubId must be greater than zero.");
            RuleFor(g => g.AwayClubId).Cascade(CascadeMode.Stop).NotNull().WithMessage("AwayClubId must be entered").GreaterThan(0).WithMessage("AwayClubId must be greater than zero.");
            RuleFor(g => g).Must(g => g.HomeClubId != g.AwayClubId).WithMessage("HomeClubId and AwayClubId cannot be the same.").When(g => g.HomeClubId is not null && g.AwayClubId is not null);
            RuleFor(g => g.ArenaId).Cascade(CascadeMode.Stop).NotNull().WithMessage("ArenaId must be entered").GreaterThan(0).WithMessage("ArenaId must be greater than zero.");
            RuleFor(g => g.SeasonId).Cascade(CascadeMode.Stop).NotNull().WithMessage("SeasonId must be entered").GreaterThan(0).WithMessage("SeasonId must be greater than zero.");
        }
    }

    public class CreateGameCommandHandler : IRequestHandler<CreateGameCommand, int>
    {
        private readonly BasketballContext context;
        private readonly IValidator<CreateGameCommand> validator;
        public CreateGameCommandHandler(BasketballContext context, IValidator<CreateGameCommand> validator)
        {
            this.context = context;
            this.validator = validator;
        }

        public async Task<int> Handle(CreateGameCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var homeClub = await context.Club.FindAsync([request.HomeClubId], cancellationToken);
            if (homeClub is null)
                throw new ClubNotFoundException(request.HomeClubId!.Value);

            var awayClub = await context.Club.FindAsync([request.AwayClubId], cancellationToken);
            if (awayClub is null)
                throw new ClubNotFoundException(request.AwayClubId!.Value);

            var arena = await context.Arena.FindAsync([request.ArenaId], cancellationToken);
            if (arena is null)
                throw new ArenaNotFoundException(request.ArenaId!.Value);

            if (request.Attendance!.Value > arena.Capacity)
                throw new ConflictException("Attendance cannot exceed arena capacity.");

            var season = await context.Season.FindAsync([request.SeasonId], cancellationToken);
            if (season is null)
                throw new SeasonNotFoundException(request.SeasonId!.Value);

            String[] seasonPeriodParsed = season.Period.Split("/");
            String gameYear = request.DateTime!.Value.Year.ToString();
            if (!seasonPeriodParsed.Contains(gameYear))
                throw new ConflictException("DateTime of the game does not belong to the season.");

            Game game = new Game
            {
                HomeClubScore = request.HomeClubScore!.Value,
                AwayClubScore = request.AwayClubScore!.Value,
                DateTime = request.DateTime!.Value,
                Attendance = request.Attendance!.Value,
                HomeClubId = request.HomeClubId!.Value,
                AwayClubId = request.AwayClubId!.Value,
                ArenaId = request.ArenaId!.Value,
                SeasonId = request.SeasonId!.Value
            };

            var participationHomeClub = await context.Participation.FindAsync([request.SeasonId, request.HomeClubId],cancellationToken);
            var participationAwayClub = await context.Participation.FindAsync([request.SeasonId, request.AwayClubId], cancellationToken);
            int addToLeague = 0;

            if (participationHomeClub is null)
                addToLeague++;

            if (participationAwayClub is null)
                addToLeague++;

            if(addToLeague > 0)
            {
                int leagueMaxNumberOfClubs = await context.League.Where(l => l.Id == season.LeagueId).Select(l => l.MaxNumberOfClubs).SingleAsync(cancellationToken);
                int currentNumberOfClubs = await context.Participation.CountAsync(p => p.SeasonId == request.SeasonId, cancellationToken);

                if (currentNumberOfClubs + addToLeague > leagueMaxNumberOfClubs)
                    throw new ConflictException("The maximum number of clubs in the league of the season would be exceeded.");
            }


            if (participationHomeClub is null)
            {
                participationHomeClub = new Participation
                {
                    SeasonId = request.SeasonId!.Value,
                    ClubId = request.HomeClubId!.Value,
                    Wins = 0,
                    Losses = 0,
                };
                context.Participation.Add(participationHomeClub);
            }

            if (participationAwayClub is null)
            {
                participationAwayClub = new Participation
                {
                    SeasonId = request.SeasonId!.Value,
                    ClubId = request.AwayClubId!.Value,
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
