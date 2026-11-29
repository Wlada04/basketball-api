using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace Application.Arenas.Queries
{
    public class GetArenasQuery : IRequest<List<ArenaDto>>
    {

    }

    public class GetArenasQueryHandler : IRequestHandler<GetArenasQuery, List<ArenaDto>>
    {
        private readonly BasketballContext context;

        public GetArenasQueryHandler (BasketballContext context)
        {
            this.context = context;
        }
        public async Task<List<ArenaDto>> Handle(GetArenasQuery request, CancellationToken cancellationToken)
        {
            var arenas = await context.Arena.Select(a => new ArenaDto(a.Id,a.Name,a.Country,a.City,a.Capacity)).ToListAsync(cancellationToken);
            return arenas;
        }
    }
}
