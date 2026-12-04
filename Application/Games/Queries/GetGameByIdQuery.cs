using FluentValidation;
using Infrastructure;
using MediatR;
using Application.Exceptions;

namespace Application.Games.Queries
{
    public class GetGameByIdQuery : IRequest<GameDto>
    {
        public int Id { get; set; }
    }

    public class GetGameByIdQueryValidator : AbstractValidator<GetGameByIdQuery>
    {
        public GetGameByIdQueryValidator()
        {
            RuleFor(g => g.Id).GreaterThan(0).WithMessage("Id must be greater than zero.");
        }
    }

    public class GetGameByIdQueryHandler : IRequestHandler<GetGameByIdQuery, GameDto>
    {
        private readonly BasketballContext context;
        private readonly IValidator<GetGameByIdQuery> validator;
        public GetGameByIdQueryHandler(BasketballContext context, IValidator<GetGameByIdQuery> validator)
        {
            this.context = context;
            this.validator = validator;
        }
        public async Task<GameDto> Handle(GetGameByIdQuery request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var game = await context.Game.FindAsync([request.Id], cancellationToken);
            if (game is null)
                throw new GameNotFoundException(request.Id);

            GameDto gameDto = new GameDto(game.Id, game.HomeClubScore, game.AwayClubScore, game.DateTime, game.Attendance, game.HomeClubId, game.AwayClubId, game.ArenaId, game.SeasonId);
            return gameDto;
        }
    }
}
