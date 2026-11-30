using Infrastructure;
using MediatR;

namespace Application.Leagues.Commands
{
    public class DeleteLeagueCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteLeagueCommandHandler : IRequestHandler<DeleteLeagueCommand>
    {
        private readonly BasketballContext context;
        public DeleteLeagueCommandHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task Handle(DeleteLeagueCommand request, CancellationToken cancellationToken)
        {
            var league = await context.League.FindAsync([request.Id],cancellationToken);
            context.Remove(league);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
