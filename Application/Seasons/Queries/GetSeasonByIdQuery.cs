using FluentValidation;
using Infrastructure;
using MediatR;
using Application.Exceptions;

namespace Application.Seasons.Queries
{
    public class GetSeasonByIdQuery : IRequest<SeasonDto>
    {
        public int Id { get; set; }
    }

    public class GetSeasonByIdQueryValidator : AbstractValidator<GetSeasonByIdQuery>
    {
        public GetSeasonByIdQueryValidator()
        {
            RuleFor(s => s.Id).GreaterThan(0).WithMessage("Id must be greater than zero.");
        }
    }

    public class GetSeasonByIdQueryHandler : IRequestHandler<GetSeasonByIdQuery, SeasonDto>
    {
        private readonly BasketballContext context;
        private readonly IValidator<GetSeasonByIdQuery> validator;
        public GetSeasonByIdQueryHandler(BasketballContext context, IValidator<GetSeasonByIdQuery> validator)
        {
            this.context = context;
            this.validator = validator;
        }
        public async Task<SeasonDto> Handle(GetSeasonByIdQuery request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var season = await context.Season.FindAsync([request.Id], cancellationToken);
            if (season is null)
                throw new SeasonNotFoundException(request.Id);

            SeasonDto seasonDto = new SeasonDto(season.Id, season.Period, season.LeagueId);
            return seasonDto;
        }
    }
}
