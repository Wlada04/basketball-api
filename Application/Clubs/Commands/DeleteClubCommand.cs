using FluentValidation;
using Infrastructure;
using MediatR;
using Application.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Application.Clubs.Commands
{
    public class DeleteClubCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteClubCommandValidator : AbstractValidator<DeleteClubCommand>
    {
        public DeleteClubCommandValidator()
        {
            RuleFor(c => c.Id).GreaterThan(0).WithMessage("Id must be greater than zero.");
        }
    }

    public class DeleteClubCommandHandler : IRequestHandler<DeleteClubCommand>
    {
        private readonly BasketballContext context;
        private readonly IValidator<DeleteClubCommand> validator;
        public DeleteClubCommandHandler(BasketballContext context, IValidator<DeleteClubCommand> validator)
        {
            this.context = context;
            this.validator = validator;
        }

        public async Task Handle(DeleteClubCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var club = await context.Club.FindAsync([request.Id], cancellationToken);
            if (club is null)
                throw new ClubNotFoundException(request.Id);

            bool hasGames = await context.Game.AnyAsync(g => g.HomeClubId == request.Id || g.AwayClubId == request.Id, cancellationToken);
            if (hasGames)
                throw new ConflictException("Club cannot be deleted because it has associated games.");

            context.Club.Remove(club);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}