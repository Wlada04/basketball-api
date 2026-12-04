using FluentValidation;
using Infrastructure;
using MediatR;
using Application.Exceptions;

namespace Application.Leagues.Queries
{
    public class GetLeagueByIdQuery : IRequest<LeagueDto>
    {
        public int Id { get; set; }
    }

    public class GetLeagueByIdQueryValidator : AbstractValidator<GetLeagueByIdQuery>
    {
        public GetLeagueByIdQueryValidator()
        {
            RuleFor(l => l.Id).GreaterThan(0).WithMessage("Id must be greater than zero.");
        }
    }

    public class GetLeagueByIdQueryHandler : IRequestHandler<GetLeagueByIdQuery, LeagueDto>
    {
        private readonly BasketballContext context;
        private readonly IValidator<GetLeagueByIdQuery> validator;
        public GetLeagueByIdQueryHandler(BasketballContext context, IValidator<GetLeagueByIdQuery> validator)
        {
            this.context = context;
            this.validator = validator;
        }
        public async Task<LeagueDto> Handle(GetLeagueByIdQuery request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var league = await context.League.FindAsync([request.Id], cancellationToken);
            if (league is null)
                throw new LeagueNotFoundException(request.Id);

            LeagueDto leagueDto = new LeagueDto(league.Id, league.Name, league.Region, league.MaxNumberOfClubs);

            return leagueDto;
        }
    }
}
