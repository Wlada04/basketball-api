using Infrastructure;
using MediatR;
using Domain;

namespace Application.Leagues.Commands
{
    public class CreateLeagueCommand : IRequest<int>
    {
        public String Name { get; set; } 
        public String Region { get; set; } 
        public int NumberOfClubs { get; set; }
    }

    public class CreateLeagueCommandHandler : IRequestHandler<CreateLeagueCommand, int>
    {
        private readonly BasketballContext context;
        public CreateLeagueCommandHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task<int> Handle(CreateLeagueCommand request, CancellationToken cancellationToken)
        {
            League league = new League
            {
                Name = request.Name,
                Region = request.Region,
                NumberOfClubs = request.NumberOfClubs
            };

            context.League.Add(league);
            await context.SaveChangesAsync(cancellationToken);
            return league.Id;
        }
    }
}
