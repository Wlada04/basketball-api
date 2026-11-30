using Infrastructure;
using MediatR;

namespace Application.Leagues.Queries
{
    public class GetLeagueByIdQuery : IRequest<LeagueDto>
    {
        public int Id { get; set; }
    }

    public class GetLeagueByIdQueryHandler : IRequestHandler<GetLeagueByIdQuery, LeagueDto>
    {
        private readonly BasketballContext context;
        public GetLeagueByIdQueryHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task<LeagueDto> Handle(GetLeagueByIdQuery request, CancellationToken cancellationToken)
        {
            var league = await context.League.FindAsync([request.Id], cancellationToken);
            LeagueDto leagueDto = new LeagueDto(league.Id, league.Name, league.Region, league.NumberOfClubs);

            return leagueDto;
        }
    }
}
