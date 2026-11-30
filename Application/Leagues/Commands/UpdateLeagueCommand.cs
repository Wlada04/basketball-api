using Infrastructure;
using MediatR;

namespace Application.Leagues.Commands
{
    public class UpdateLeagueCommand : IRequest
    {
        public int Id { get; set; }
        public String? Name { get; set; }
        public String? Region { get; set; }
        public int? NumberOfClubs { get; set; }
    }

    public class UpdateLeagueCommandHandler : IRequestHandler<UpdateLeagueCommand>
    {
        private readonly BasketballContext context;
        public UpdateLeagueCommandHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task Handle(UpdateLeagueCommand request, CancellationToken cancellationToken)
        {
            var league = await context.League.FindAsync([request.Id], cancellationToken);

            league.Name = request.Name ?? league.Name;
            league.Region = request.Region ?? league.Region;
            league.NumberOfClubs = request.NumberOfClubs ?? league.NumberOfClubs;

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
