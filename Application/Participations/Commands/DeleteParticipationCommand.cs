using Infrastructure;
using MediatR;

namespace Application.Participations.Commands
{
    public class DeleteParticipationCommand : IRequest
    {
        public int SeasonId { get; set; }
        public int ClubId { get; set; }
    }

    public class DeleteParticipationCommandHandler : IRequestHandler<DeleteParticipationCommand>
    {
        private readonly BasketballContext context;
        public DeleteParticipationCommandHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task Handle(DeleteParticipationCommand request, CancellationToken cancellationToken)
        {
            var participation = await context.Participation.FindAsync([request.SeasonId, request.ClubId], cancellationToken);
            context.Participation.Remove(participation);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
