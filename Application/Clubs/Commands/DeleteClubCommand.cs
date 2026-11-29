using Infrastructure;
using MediatR;

namespace Application.Clubs.Commands
{
    public class DeleteClubCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteClubCommandHandler : IRequestHandler<DeleteClubCommand>
    {
        private readonly BasketballContext context;
        public DeleteClubCommandHandler(BasketballContext context)
        {
            this.context = context;
        }

        public async Task Handle(DeleteClubCommand request, CancellationToken cancellationToken)
        {
            var club = await context.Club.FindAsync([request.Id], cancellationToken);
            context.Club.Remove(club);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
