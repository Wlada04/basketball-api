using Infrastructure;
using MediatR;

namespace Application.Participations.Queries
{
    public class GetParticipationByIdQuery : IRequest<ParticipationDto>
    {
        public int SeasonId { get; set; }
        public int ClubId { get; set; }
    }

    public class GetParticipationByIdQueryHandler : IRequestHandler<GetParticipationByIdQuery, ParticipationDto>
    {
        private readonly BasketballContext context;
        public GetParticipationByIdQueryHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task<ParticipationDto> Handle(GetParticipationByIdQuery request, CancellationToken cancellationToken)
        {
            var participation = await context.Participation.FindAsync([request.SeasonId, request.ClubId], cancellationToken);
            ParticipationDto participationDto = new ParticipationDto(participation.SeasonId, participation.ClubId, participation.Wins, participation.Losses);
            return participationDto;
        }
    }
}
