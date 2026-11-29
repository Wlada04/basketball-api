using Infrastructure;
using MediatR;
using Domain;

namespace Application.Clubs.Commands
{
    public class CreateClubCommand : IRequest<int>
    {
        public String Name { get; set; }
        public String Country { get; set; }
        public String City { get; set; }
    }
    public class CreateClubCommandHandler : IRequestHandler<CreateClubCommand, int>
    {
        private readonly BasketballContext context;
        public CreateClubCommandHandler(BasketballContext context)
        {
            this.context = context;
        }
        public async Task<int> Handle(CreateClubCommand request, CancellationToken cancellationToken)
        {
            Club club = new Club
            {
                Name = request.Name,
                Country = request.Country,
                City = request.City
            };

            context.Club.Add(club);
            await context.SaveChangesAsync(cancellationToken);
            return club.Id;
        }
    }
}
