using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Participations.Queries
{
    public class GetParticipationsQuery : IRequest<List<ParticipationDto>>
    {

    }

    public class GetParticipationsQueryHandler : IRequestHandler<GetParticipationsQuery, List<ParticipationDto>>
    {
        private readonly BasketballContext context;
        public GetParticipationsQueryHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task<List<ParticipationDto>> Handle(GetParticipationsQuery request, CancellationToken cancellationToken)
        {
            var participations = await context.Participation.Select(p => new ParticipationDto(p.SeasonId, p.ClubId, p.Wins, p.Losses)).ToListAsync(cancellationToken);
            return participations;
        }
    }
}
