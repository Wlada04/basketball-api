
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Clubs.Queries
{
    public class GetClubsQuery : IRequest<List<ClubDto>>
    {

    }

    public class GetClubsQueryHandler : IRequestHandler<GetClubsQuery, List<ClubDto>>
    {
        private readonly BasketballContext context;
        public GetClubsQueryHandler(BasketballContext context)
        {
            this.context = context;
        }

        public async Task<List<ClubDto>> Handle(GetClubsQuery request, CancellationToken cancellationToken)
        {
            var clubs = await context.Club.Select(c => new ClubDto(c.Id,c.Name,c.Country,c.City)).ToListAsync(cancellationToken);
            return clubs;
        }
    }
}
