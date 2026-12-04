using Domain;
using FluentValidation;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Application.Exceptions;

namespace Application.Participations.Commands
{
    public class CreateParticipationCommand : IRequest
    {
        public int? SeasonId { get; set; }
        public int? ClubId { get; set; }
    }

    public class CreateParticipationCommandValidator : AbstractValidator<CreateParticipationCommand>
    {
        public CreateParticipationCommandValidator()
        {
            RuleFor(p => p.SeasonId).Cascade(CascadeMode.Stop).NotNull().WithMessage("SeasonId must be entered.").GreaterThan(0).WithMessage("SeasonId must be greater than zero.");
            RuleFor(p => p.ClubId).Cascade(CascadeMode.Stop).NotNull().WithMessage("ClubId must be entered.").GreaterThan(0).WithMessage("ClubId must be greater than zero.");
        }
    }

    public class CreateParticipationCommandHandler : IRequestHandler<CreateParticipationCommand>
    {
        private readonly BasketballContext context;
        private readonly IValidator<CreateParticipationCommand> validator;
        public CreateParticipationCommandHandler(BasketballContext context, IValidator<CreateParticipationCommand> validator)
        {
            this.context = context;
            this.validator = validator;
        }
        public async Task Handle(CreateParticipationCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var season = await context.Season.FindAsync([request.SeasonId], cancellationToken);
            if (season is null)
                throw new SeasonNotFoundException(request.SeasonId!.Value);

            var club = await context.Club.FindAsync([request.ClubId], cancellationToken);
            if (club is null)
                throw new ClubNotFoundException(request.ClubId!.Value);

            bool participationExists = await context.Participation.AnyAsync(p => p.SeasonId == request.SeasonId && p.ClubId == request.ClubId, cancellationToken);
            if (participationExists)
                throw new ConflictException("The club already participates in this season.");

            int maxNumberOfClubs = await context.League.Where(l => l.Id == season.LeagueId).Select(l => l.MaxNumberOfClubs).SingleAsync(cancellationToken);
            int currentNumberOfClubs = await context.Participation.CountAsync(p => p.SeasonId == request.SeasonId, cancellationToken);
            if (currentNumberOfClubs >= maxNumberOfClubs)
                throw new ConflictException("The maximum number of clubs in the season has been reached.");



            Participation participation = new Participation
            {
                SeasonId = request.SeasonId!.Value,
                ClubId = request.ClubId!.Value,
                Wins = 0,
                Losses = 0
            };

            context.Participation.Add(participation);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
