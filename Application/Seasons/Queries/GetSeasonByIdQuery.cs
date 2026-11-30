using Infrastructure;
using MediatR;

namespace Application.Seasons.Queries
{
    public class GetSeasonByIdQuery : IRequest<SeasonDto>
    {
        public int Id { get; set; }
    }

    public class GetSeasonByIdQueryHandler : IRequestHandler<GetSeasonByIdQuery, SeasonDto>
    {
        private readonly BasketballContext context;
        public GetSeasonByIdQueryHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task<SeasonDto> Handle(GetSeasonByIdQuery request, CancellationToken cancellationToken)
        {
            var season = await context.Season.FindAsync([request.Id], cancellationToken);
            SeasonDto seasonDto = new SeasonDto(season.Id, season.Period, season.LeagueId);
            return seasonDto;
        }
    }
}
