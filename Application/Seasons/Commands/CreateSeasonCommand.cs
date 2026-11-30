using MediatR;
using Infrastructure;
using Domain;

namespace Application.Seasons.Commands
{
    public class CreateSeasonCommand : IRequest<int>
    {
        public String Period { get; set; }
        public int LeagueId { get; set; }
    }

    public class CreateSeasonCommandHandler : IRequestHandler<CreateSeasonCommand, int>
    {
        private readonly BasketballContext context;
        public CreateSeasonCommandHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task<int> Handle(CreateSeasonCommand request, CancellationToken cancellationToken)
        {
            Season season = new Season
            {
                Period = request.Period,
                LeagueId = request.LeagueId
            };

            context.Season.Add(season);
            await context.SaveChangesAsync(cancellationToken);
            return season.Id;
        }
    }
}
