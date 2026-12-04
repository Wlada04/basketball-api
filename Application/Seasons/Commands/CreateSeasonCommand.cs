using MediatR;
using Infrastructure;
using Domain;
using FluentValidation;
using Application.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Application.Seasons.Commands
{
    public class CreateSeasonCommand : IRequest<int>
    {
        public String? Period { get; set; }
        public int? LeagueId { get; set; }
    }

    public class CreateSeasonCommandValidator : AbstractValidator<CreateSeasonCommand>
    {
        public CreateSeasonCommandValidator()
        {
            RuleFor(s => s.Period).Cascade(CascadeMode.Stop).NotNull().WithMessage("Period must be entered.").NotEmpty().WithMessage("Period cannot be empty string.").Matches(@"^[0-9]{4}/[0-9]{4}\z").WithMessage("Period must be in format YYYY/YYYY").Must(period =>
            {
                String[] parsed = period!.Split('/');
                return int.Parse(parsed[0])>0 && int.Parse(parsed[0]) + 1 == int.Parse(parsed[1]);
            }).WithMessage("The second year must be one greater than the first year.");

            RuleFor(s => s.LeagueId).Cascade(CascadeMode.Stop).NotNull().WithMessage("LeagueId must be entered.").GreaterThan(0).WithMessage("LeagueId must be greater than zero");
        }
    }

    public class CreateSeasonCommandHandler : IRequestHandler<CreateSeasonCommand, int>
    {
        private readonly BasketballContext context;
        private readonly IValidator<CreateSeasonCommand> validator;
        public CreateSeasonCommandHandler(BasketballContext context, IValidator<CreateSeasonCommand> validator)
        {
            this.context = context;
            this.validator = validator;
        }
        public async Task<int> Handle(CreateSeasonCommand request, CancellationToken cancellationToken)
        {
            request.Period = request.Period?.Trim();

            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var league = await context.League.FindAsync([request.LeagueId], cancellationToken);
            if (league is null)
                throw new LeagueNotFoundException(request.LeagueId!.Value);

            bool seasonExists = await context.Season.AnyAsync(s => s.LeagueId==request.LeagueId && s.Period==request.Period, cancellationToken);
            if (seasonExists)
                throw new ConflictException("Season with this period already exists in the specified league.");

            Season season = new Season
            {
                Period = request.Period!,
                LeagueId = request.LeagueId!.Value
            };

            context.Season.Add(season);
            await context.SaveChangesAsync(cancellationToken);
            return season.Id;
        }
    }
}
