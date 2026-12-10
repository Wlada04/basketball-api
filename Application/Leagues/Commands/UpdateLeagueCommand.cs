using FluentValidation;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Application.Exceptions;

namespace Application.Leagues.Commands
{
    public class UpdateLeagueCommand : IRequest
    {
        public int Id { get; set; }
        public String? Name { get; set; }
        public String? Region { get; set; }
        public int? MaxNumberOfClubs { get; set; }
    }
    public class UpdateLeagueCommandValidator : AbstractValidator<UpdateLeagueCommand>
    {
        public UpdateLeagueCommandValidator()
        {
            RuleFor(l => l).Must(l => l.Name is not null || l.Region is not null || l.MaxNumberOfClubs is not null).WithMessage("At least one property must be provided.");
            RuleFor(l => l.Id).GreaterThan(0).WithMessage("Id must be greater than zero.");
            RuleFor(l => l.Name).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Name cannot be empty string.").MaximumLength(50).WithMessage("Name cannot exceed 50 characters.").When(l => l.Name is not null);
            RuleFor(l => l.Region).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Region cannot be empty string.").MaximumLength(50).WithMessage("Region cannot exceed 50 characters.").When(l => l.Region is not null);
            RuleFor(l => l.MaxNumberOfClubs).GreaterThanOrEqualTo(2).WithMessage("MaxNumberOfClubs must be greater than or equal to 2.").When(l => l.MaxNumberOfClubs is not null);
        }
    }

    public class UpdateLeagueCommandHandler : IRequestHandler<UpdateLeagueCommand>
    {
        private readonly BasketballContext context;
        private readonly IValidator<UpdateLeagueCommand> validator;
        public UpdateLeagueCommandHandler(BasketballContext context, IValidator<UpdateLeagueCommand> validator)
        {
            this.context = context;
            this.validator = validator;
        }
        public async Task Handle(UpdateLeagueCommand request, CancellationToken cancellationToken)
        {
            request.Name = request.Name?.Trim();
            request.Region = request.Region?.Trim();

            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var league = await context.League.FindAsync([request.Id], cancellationToken);
            if (league is null)
                throw new LeagueNotFoundException(request.Id);

            if (request.Name is not null)
            {
                bool leagueExists = await context.League.AnyAsync(l => l.Name == request.Name && l.Id != request.Id, cancellationToken);
                if (leagueExists)
                    throw new ConflictException("League with this name already exists.");
            }

            if (request.MaxNumberOfClubs is not null)
            {
                bool exceedsLimit = await context.Season.AnyAsync(s => s.LeagueId == request.Id && s.Participations.Count > request.MaxNumberOfClubs.Value, cancellationToken);
                if (exceedsLimit)
                    throw new ConflictException("MaxNumberOfClubs cannot be lower than the number of clubs in any existing season.");
            }

            league.Name = request.Name ?? league.Name;
            league.Region = request.Region ?? league.Region;
            league.MaxNumberOfClubs = request.MaxNumberOfClubs ?? league.MaxNumberOfClubs;

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
