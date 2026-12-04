using FluentValidation;
using Infrastructure;
using MediatR;
using Application.Exceptions;

namespace Application.Games.Commands
{
    public class DeleteGameCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteGameCommandValidator : AbstractValidator<DeleteGameCommand>
    {
        public DeleteGameCommandValidator()
        {
            RuleFor(g => g.Id).GreaterThan(0).WithMessage("Id must be greater than zero.");
        }
    }
    public class DeleteGameCommandHandler : IRequestHandler<DeleteGameCommand>
    {
        private readonly BasketballContext context;
        private readonly IValidator<DeleteGameCommand> validator;
        public DeleteGameCommandHandler(BasketballContext context, IValidator<DeleteGameCommand> validator)
        {
            this.context = context;
            this.validator = validator;
        }
        public async Task Handle(DeleteGameCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var game = await context.Game.FindAsync([request.Id], cancellationToken);
            if (game is null)
                throw new GameNotFoundException(request.Id);


            var participationHomeClub = await context.Participation.FindAsync([game.SeasonId, game.HomeClubId], cancellationToken);
            var participationAwayClub = await context.Participation.FindAsync([game.SeasonId, game.AwayClubId], cancellationToken);

            if (participationHomeClub is null)
                throw new ParticipationNotFoundException(game.SeasonId, game.HomeClubId);

            if (participationAwayClub is null)
                throw new ParticipationNotFoundException(game.SeasonId, game.AwayClubId);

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
