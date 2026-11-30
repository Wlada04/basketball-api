using Infrastructure;
using MediatR;

namespace Application.Seasons.Commands
{
    public class DeleteSeasonCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteSeasonCommandHandler : IRequestHandler<DeleteSeasonCommand>
    {
        private readonly BasketballContext context;
        public DeleteSeasonCommandHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task Handle(DeleteSeasonCommand request, CancellationToken cancellationToken)
        {
            var season = await context.Season.FindAsync([request.Id], cancellationToken);
            context.Season.Remove(season);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
