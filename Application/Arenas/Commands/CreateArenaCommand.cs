using MediatR;
using Domain;
using Infrastructure;


namespace Application.Arenas.Commands
{
    public class CreateArenaCommand : IRequest<int>
    {
        public String Name { get; set; }
        public String Country { get; set; }
        public String City { get; set; }
        public int Capacity { get; set; }
    }
    public class CreateArenaCommandHandler : IRequestHandler<CreateArenaCommand, int>
    {
        private readonly BasketballContext context;

        public CreateArenaCommandHandler(BasketballContext context) {
            this.context = context;
        }
        public async Task<int> Handle(CreateArenaCommand request, CancellationToken cancellationToken)
        {
            Arena arena = new Arena
            {
                Name = request.Name,
                Country = request.Country,
                City = request.City,
                Capacity =  request.Capacity
            };

            context.Arena.Add(arena);
            await context.SaveChangesAsync(cancellationToken);
            return arena.Id;
        }
    }
}
