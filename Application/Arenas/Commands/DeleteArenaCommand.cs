using Infrastructure;
using MediatR;

namespace Application.Arenas.Commands
{
    public class DeleteArenaCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteArenaCommandHandler : IRequestHandler<DeleteArenaCommand>
    {
        private readonly BasketballContext context;
        public DeleteArenaCommandHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task Handle(DeleteArenaCommand request, CancellationToken cancellationToken)
        {
            var arena = await context.Arena.FindAsync([request.Id], cancellationToken);
            context.Arena.Remove(arena);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
