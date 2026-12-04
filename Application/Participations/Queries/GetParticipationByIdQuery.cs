using Application.Exceptions;
using FluentValidation;
using Infrastructure;
using MediatR;

namespace Application.Participations.Queries
{
    public class GetParticipationByIdQuery : IRequest<ParticipationDto>
    {
        public int SeasonId { get; set; }
        public int ClubId { get; set; }
    }

    public class GetParticipationByIdQueryValidator : AbstractValidator<GetParticipationByIdQuery>
    {
        public GetParticipationByIdQueryValidator()
        {
            RuleFor(s => s.SeasonId).GreaterThan(0).WithMessage("SeasonId must be greater than zero.");
            RuleFor(s => s.ClubId).GreaterThan(0).WithMessage("ClubId must be greater than zero.");
        }
    }

    public class GetParticipationByIdQueryHandler : IRequestHandler<GetParticipationByIdQuery, ParticipationDto>
    {
        private readonly BasketballContext context;
        private readonly IValidator<GetParticipationByIdQuery> validator;
        public GetParticipationByIdQueryHandler(BasketballContext context, IValidator<GetParticipationByIdQuery> validator)
        {
            this.context = context;
            this.validator = validator;
        }
        public async Task<ParticipationDto> Handle(GetParticipationByIdQuery request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var participation = await context.Participation.FindAsync([request.SeasonId, request.ClubId], cancellationToken);
            if (participation is null)
                throw new ParticipationNotFoundException(request.SeasonId, request.ClubId);

            ParticipationDto participationDto = new ParticipationDto(participation.SeasonId, participation.ClubId, participation.Wins, participation.Losses);
            return participationDto;
        }
    }
}
