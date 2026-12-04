using FluentValidation;
using Infrastructure;
using MediatR;
using Application.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Application.Participations.Commands
{
    public class DeleteParticipationCommand : IRequest
    {
        public int SeasonId { get; set; }
        public int ClubId { get; set; }
    }

    public class DeleteParticipationCommandValidator : AbstractValidator<DeleteParticipationCommand>
    {
        public DeleteParticipationCommandValidator()
        {
            RuleFor(s => s.SeasonId).GreaterThan(0).WithMessage("SeasonId must be greater than zero.");
            RuleFor(s => s.ClubId).GreaterThan(0).WithMessage("ClubId must be greater than zero.");
        }
    }

    public class DeleteParticipationCommandHandler : IRequestHandler<DeleteParticipationCommand>
    {
        private readonly BasketballContext context;
        private readonly IValidator<DeleteParticipationCommand> validator;
        public DeleteParticipationCommandHandler(BasketballContext context, IValidator<DeleteParticipationCommand> validator)
        {
            this.context = context;
            this.validator = validator;
        }
        public async Task Handle(DeleteParticipationCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);
            
            var participation = await context.Participation.FindAsync([request.SeasonId, request.ClubId], cancellationToken);
            if (participation is null)
                throw new ParticipationNotFoundException(request.SeasonId, request.ClubId);

            bool hasGames = await context.Game.AnyAsync(g => (g.HomeClubId == request.ClubId || g.AwayClubId == request.ClubId) && g.SeasonId == request.SeasonId, cancellationToken);
            if (hasGames)
                throw new ConflictException("Participation cannot be deleted because the club has associated games in this season.");

            context.Participation.Remove(participation);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
