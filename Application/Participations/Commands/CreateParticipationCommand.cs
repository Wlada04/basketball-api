using Domain;
using Infrastructure;
using MediatR;

namespace Application.Participations.Commands
{
    public class CreateParticipationCommand : IRequest
    {
        public int SeasonId { get; set; }
        public int ClubId { get; set; }
    }

    public class CreateParticipationCommandHandler : IRequestHandler<CreateParticipationCommand>
    {
        private readonly BasketballContext context;
        public CreateParticipationCommandHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task Handle(CreateParticipationCommand request, CancellationToken cancellationToken)
        {
            Participation participation = new Participation
            {
                SeasonId = request.SeasonId,
                ClubId = request.ClubId
            };

            context.Participation.Add(participation);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
