using Infrastructure;
using MediatR;

namespace Application.Arenas.Commands
{
    public class UpdateArenaCommand : IRequest
    {
        public int Id { get; set; }
        public String? Name { get; set; } 
        public String? Country { get; set; }
        public String? City { get; set; }
        public int? Capacity { get; set; }
    }

    public class UpdateArenaCommandHandler : IRequestHandler<UpdateArenaCommand>
    {
        private readonly BasketballContext context;
        public UpdateArenaCommandHandler(BasketballContext context)
        {
            this.context = context;
        } 
        public async Task Handle(UpdateArenaCommand request, CancellationToken cancellationToken)
        {
            var arena = await context.Arena.FindAsync([request.Id], cancellationToken);

            arena.Name = request.Name ?? arena.Name;
            arena.Country = request.Country ?? arena.Country;
            arena.City = request.City ?? arena.City;
            arena.Capacity = request.Capacity ?? arena.Capacity;

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
