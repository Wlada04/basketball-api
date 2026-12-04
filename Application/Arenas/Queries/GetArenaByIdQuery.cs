using FluentValidation;
using Infrastructure;
using MediatR;
using Application.Exceptions;

namespace Application.Arenas.Queries
{
    public class GetArenaByIdQuery : IRequest<ArenaDto>
    {
        public int Id { get; set; }
    }

    public class GetArenaByIdQueryValidator : AbstractValidator<GetArenaByIdQuery>
    {
        public GetArenaByIdQueryValidator()
        {
            RuleFor(r => r.Id).GreaterThan(0).WithMessage("Id must be greater than zero.");
        }
    }

    public class GetArenaByIdQueryHandler : IRequestHandler<GetArenaByIdQuery, ArenaDto>
    {
        private readonly BasketballContext context;
        private readonly IValidator<GetArenaByIdQuery> validator;
        public GetArenaByIdQueryHandler(BasketballContext context, IValidator<GetArenaByIdQuery> validator)
        {
            this.context = context;
            this.validator = validator;
        }
        public async Task<ArenaDto> Handle(GetArenaByIdQuery request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var arena = await context.Arena.FindAsync([request.Id],cancellationToken);
            if (arena is null)
                throw new ArenaNotFoundException(request.Id);

            ArenaDto arenaDto = new ArenaDto(arena.Id, arena.Name, arena.Country, arena.City, arena.Capacity);
            return arenaDto;
        }
    }
}
