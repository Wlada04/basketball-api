using Infrastructure;
using MediatR;

namespace Application.Arenas.Queries
{
    public class GetArenaByIdQuery : IRequest<ArenaDto>
    {
        public int Id { get; set; }
    }

    public class GetArenaByIdQueryHandler : IRequestHandler<GetArenaByIdQuery, ArenaDto>
    {
        private readonly BasketballContext context;
        public GetArenaByIdQueryHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task<ArenaDto> Handle(GetArenaByIdQuery request, CancellationToken cancellationToken)
        {
            var arena = await context.Arena.FindAsync([request.Id],cancellationToken);
            ArenaDto arenaDto = new ArenaDto(arena.Id, arena.Name, arena.Country, arena.City, arena.Capacity);
            return arenaDto;
        }
    }
}
