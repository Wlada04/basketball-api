using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Seasons.Queries
{
    public class GetSeasonsQuery : IRequest<List<SeasonDto>>
    {

    }

    public class GetSeasonsQueryHandler : IRequestHandler<GetSeasonsQuery,List<SeasonDto>>
    {
        private readonly BasketballContext context;
        public GetSeasonsQueryHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task<List<SeasonDto>> Handle(GetSeasonsQuery request, CancellationToken cancellationToken)
        {
            var seasons = await context.Season.Select(s => new SeasonDto(s.Id, s.Period, s.LeagueId)).ToListAsync(cancellationToken);
            return seasons;
        }
    }
}
