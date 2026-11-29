using Infrastructure;
using MediatR;

namespace Application.Clubs.Queries
{
    public class GetClubByIdQuery : IRequest<ClubDto>
    {
        public int Id { get; set; }
    }

    public class GetClubByIdQueryHandler : IRequestHandler<GetClubByIdQuery, ClubDto>
    {
        private readonly BasketballContext context;
        public GetClubByIdQueryHandler(BasketballContext context)
        {
            this.context = context;
        }

        public async Task<ClubDto> Handle(GetClubByIdQuery request, CancellationToken cancellationToken)
        {
            var club = await context.Club.FindAsync([request.Id], cancellationToken);
            ClubDto clubDto = new ClubDto(club.Id, club.Name, club.Country, club.City);
            return clubDto;
        }
    }
}
