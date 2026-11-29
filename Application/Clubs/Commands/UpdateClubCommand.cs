using Infrastructure;
using MediatR;


namespace Application.Clubs.Commands
{
    public class UpdateClubCommand : IRequest
    {
        public int Id { get; set; }
        public String? Name { get; set; }
        public String? Country { get; set; } 
        public String? City { get; set; } 
    }

    public class UpdateClubCommandHandler : IRequestHandler<UpdateClubCommand>
    {
        private readonly BasketballContext context;
        public UpdateClubCommandHandler(BasketballContext context)
        {
            this.context = context;
        }

        public async Task Handle(UpdateClubCommand request, CancellationToken cancellationToken)
        {
            var club = await context.Club.FindAsync([request.Id],cancellationToken);

            club.Name = request.Name ?? club.Name;
            club.Country = request.Country ?? club.Country;
            club.City = request.City ?? club.City;

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
