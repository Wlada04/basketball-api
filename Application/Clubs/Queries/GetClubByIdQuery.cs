using FluentValidation;
using Infrastructure;
using MediatR;
using Application.Exceptions;

namespace Application.Clubs.Queries
{
    public class GetClubByIdQuery : IRequest<ClubDto>
    {
        public int Id { get; set; }
    }

    public class GetClubByIdQueryValidator : AbstractValidator<GetClubByIdQuery>
    {
        public GetClubByIdQueryValidator()
        {
            RuleFor(c => c.Id).GreaterThan(0).WithMessage("Id must be greater than zero.");
        }
    }
    public class GetClubByIdQueryHandler : IRequestHandler<GetClubByIdQuery, ClubDto>
    {
        private readonly BasketballContext context;
        private readonly IValidator<GetClubByIdQuery> validator;
        public GetClubByIdQueryHandler(BasketballContext context, IValidator<GetClubByIdQuery> validator)
        {
            this.context = context;
            this.validator = validator;
        }

        public async Task<ClubDto> Handle(GetClubByIdQuery request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var club = await context.Club.FindAsync([request.Id], cancellationToken);
            if (club is null)
                throw new ClubNotFoundException(request.Id);

            ClubDto clubDto = new ClubDto(club.Id, club.Name, club.Country, club.City);
            return clubDto;
        }
    }
}
