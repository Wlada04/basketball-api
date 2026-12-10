using FluentValidation;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Games.Queries
{
    public class GetGamesQuery : IRequest<List<GameDto>>
    {
        public String? HomeClubName { get; set; }
        public String? AwayClubName { get; set; }
        public String? ClubName { get; set; }
        public String? Period { get; set; }
        public String? LeagueName { get; set; }
        public String? ArenaName { get; set; }
    }

    public class GetGamesQueryValidator : AbstractValidator<GetGamesQuery>
    {
        public GetGamesQueryValidator()
        {
            RuleFor(g => g).Must(g => g.AwayClubName is null && g.HomeClubName is null).WithMessage("ClubName cannot be combined with HomeClubName or AwayClubName.").When(g => g.ClubName is not null);
            RuleFor(g => g.HomeClubName).NotEmpty().WithMessage("Home club name cannot be empty.").MaximumLength(50).WithMessage("Home club name cannot exceed 50 characters.").When(g => g.HomeClubName is not null);
            RuleFor(g => g.AwayClubName).NotEmpty().WithMessage("Away club name cannot be empty.").MaximumLength(50).WithMessage("Away club name cannot exceed 50 characters.").When(g => g.AwayClubName is not null);
            RuleFor(g => g.ClubName).NotEmpty().WithMessage("Club name cannot be empty.").MaximumLength(50).WithMessage("Club name cannot exceed 50 characters.").When(g => g.ClubName is not null);
            RuleFor(g => g.LeagueName).NotEmpty().WithMessage("League name cannot be empty.").MaximumLength(50).WithMessage("League name cannot exceed 50 characters.").When(g => g.LeagueName is not null);
            RuleFor(g => g.ArenaName).NotEmpty().WithMessage("Arena name cannot be empty.").MaximumLength(50).WithMessage("Arena name cannot exceed 50 characters.").When(g => g.ArenaName is not null);
            RuleFor(g => g.Period).NotEmpty().WithMessage("Period cannot be empty.").MaximumLength(9).WithMessage("Period cannot exceed 9 characters.").When(g => g.Period is not null);
        }
    }

    public class GetGamesQueryHandler : IRequestHandler<GetGamesQuery, List<GameDto>>
    {
        private readonly BasketballContext context;
        private readonly IValidator<GetGamesQuery> validator;
        public GetGamesQueryHandler(BasketballContext context, IValidator<GetGamesQuery> validator)
        {
            this.context = context;
            this.validator = validator;
        }
        public async Task<List<GameDto>> Handle(GetGamesQuery request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var games = context.Game.AsQueryable();

            if (request.HomeClubName is not null)
            {
                request.HomeClubName = request.HomeClubName.Trim();
                games = games.Where(g => g.HomeClub!.Name.StartsWith(request.HomeClubName));
            }
                

            if (request.AwayClubName is not null)
            {
                request.AwayClubName = request.AwayClubName.Trim();
                games = games.Where(g => g.AwayClub!.Name.StartsWith(request.AwayClubName));
            }
               

            if (request.ClubName is not null)
            {
                request.ClubName = request.ClubName.Trim();
                games = games.Where(g => g.AwayClub!.Name.StartsWith(request.ClubName) || g.HomeClub!.Name.StartsWith(request.ClubName));
            }
                

            if (request.Period is not null)
            {
                request.Period = request.Period.Trim();
                games = games.Where(g => g.Season!.Period.StartsWith(request.Period));
            }
                

            if (request.LeagueName is not null)
            {
                request.LeagueName = request.LeagueName.Trim();
                games = games.Where(g => g.Season!.League!.Name.StartsWith(request.LeagueName));
            }

            if (request.ArenaName is not null)
            {
                request.ArenaName = request.ArenaName.Trim();
                games = games.Where(g => g.Arena!.Name.StartsWith(request.ArenaName));
            }
                

            var gamesDto = await games.Select(g => new GameDto(
                     g.Id, g.HomeClubScore, g.AwayClubScore, g.DateTime, g.Attendance, g.HomeClubId, g.AwayClubId, g.ArenaId, g.SeasonId
                       )).ToListAsync(cancellationToken);

            return gamesDto;
        }
    }
}
