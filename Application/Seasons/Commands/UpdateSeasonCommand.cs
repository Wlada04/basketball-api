using Infrastructure;
using MediatR;

namespace Application.Seasons.Commands
{
    public class UpdateSeasonCommand : IRequest
    {
        public int Id { get; set; }
        public String? Period { get; set; }
        public int? LeagueId { get; set; }
    }

    public class UpdateSeasonCommandHandler : IRequestHandler<UpdateSeasonCommand>
    {
        private readonly BasketballContext context;
        public UpdateSeasonCommandHandler(BasketballContext context)
        {
            this.context = context;
        } 
        public async Task Handle(UpdateSeasonCommand request, CancellationToken cancellationToken)
        {
            var season = await context.Season.FindAsync([request.Id], cancellationToken);

            season.Period = request.Period ?? season.Period;
            season.LeagueId = request.LeagueId ?? season.LeagueId;

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
