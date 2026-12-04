using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Leagues.Queries
{
    public class GetLeaguesQuery : IRequest<List<LeagueDto>>
    {

    }

    public class GetLeaguesQueryHandler : IRequestHandler<GetLeaguesQuery, List<LeagueDto>>
    {
        private readonly BasketballContext context;
        public GetLeaguesQueryHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task<List<LeagueDto>> Handle(GetLeaguesQuery request, CancellationToken cancellationToken)
        {
            var leagues = await context.League.Select(l => new LeagueDto(l.Id, l.Name, l.Region, l.MaxNumberOfClubs)).ToListAsync(cancellationToken);
            return leagues; 
        }
    }
}
