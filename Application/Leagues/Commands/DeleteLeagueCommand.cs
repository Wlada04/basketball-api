using FluentValidation;
using Infrastructure;
using MediatR;
using Application.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Application.Leagues.Commands
{
    public class DeleteLeagueCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteLeagueCommandValidator : AbstractValidator<DeleteLeagueCommand>
    {
        public DeleteLeagueCommandValidator()
        {
            RuleFor(l => l.Id).GreaterThan(0).WithMessage("Id must be greater than zero.");
        }
    }
    public class DeleteLeagueCommandHandler : IRequestHandler<DeleteLeagueCommand>
    {
        private readonly BasketballContext context;
        private readonly IValidator<DeleteLeagueCommand> validator;
        public DeleteLeagueCommandHandler(BasketballContext context, IValidator<DeleteLeagueCommand> validator)
        {
            this.context = context;
            this.validator = validator;
        }
        public async Task Handle(DeleteLeagueCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var league = await context.League.FindAsync([request.Id],cancellationToken);
            if (league is null)
                throw new LeagueNotFoundException(request.Id);

            var hasSeasons = await context.Season.AnyAsync(s => s.LeagueId == request.Id, cancellationToken);
            if (hasSeasons)
                throw new ConflictException("League cannot be deleted because it has associated seasons.");

            context.League.Remove(league);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
