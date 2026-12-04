using FluentValidation;
using Infrastructure;
using MediatR;
using Application.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Application.Seasons.Commands
{
    public class DeleteSeasonCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteSeasonCommandValidator : AbstractValidator<DeleteSeasonCommand>
    {
        public DeleteSeasonCommandValidator()
        {
            RuleFor(s => s.Id).GreaterThan(0).WithMessage("Id must be greater than zero.");
        }
    }

    public class DeleteSeasonCommandHandler : IRequestHandler<DeleteSeasonCommand>
    {
        private readonly BasketballContext context;
        private readonly IValidator<DeleteSeasonCommand> validator;
        public DeleteSeasonCommandHandler(BasketballContext context, IValidator<DeleteSeasonCommand> validator)
        {
            this.context = context;
            this.validator = validator;
        }
        public async Task Handle(DeleteSeasonCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var season = await context.Season.FindAsync([request.Id], cancellationToken);
            if (season is null)
                throw new SeasonNotFoundException(request.Id);

            bool hasGames = await context.Game.AnyAsync(g => g.SeasonId == request.Id, cancellationToken);
            if (hasGames)
                throw new ConflictException("Season cannot be deleted because it has associated games.");

            context.Season.Remove(season);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
