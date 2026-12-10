using Application.Exceptions;
using Domain;
using FluentValidation;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Leagues.Commands
{
    public class CreateLeagueCommand : IRequest<int>
    {
        public String? Name { get; set; } 
        public String? Region { get; set; } 
        public int? MaxNumberOfClubs { get; set; }
    }

    public class CreateLeagueCommandValidator : AbstractValidator<CreateLeagueCommand>
    {
        public CreateLeagueCommandValidator()
        {
            RuleFor(l => l.Name).Cascade(CascadeMode.Stop).NotNull().WithMessage("Name must be entered.").NotEmpty().WithMessage("Name cannot be empty string.").MaximumLength(50).WithMessage("Name cannot exceed 50 characters.");
            RuleFor(l => l.Region).Cascade(CascadeMode.Stop).NotNull().WithMessage("Region must be entered.").NotEmpty().WithMessage("Region cannot be empty string.").MaximumLength(50).WithMessage("Region cannot exceed 50 characters.");
            RuleFor(l => l.MaxNumberOfClubs).Cascade(CascadeMode.Stop).NotNull().WithMessage("MaxNumberOfClubs must be entered").GreaterThanOrEqualTo(2).WithMessage("MaxNumberOfClubs must be greater than or equal to 2.");
        }
    }

    public class CreateLeagueCommandHandler : IRequestHandler<CreateLeagueCommand, int>
    {
        private readonly BasketballContext context;
        private readonly IValidator<CreateLeagueCommand> validator;
        public CreateLeagueCommandHandler(BasketballContext context, IValidator<CreateLeagueCommand> validator)
        {
            this.context = context;
            this.validator = validator;
        }
        public async Task<int> Handle(CreateLeagueCommand request, CancellationToken cancellationToken)
        {
            request.Name = request.Name?.Trim();
            request.Region = request.Region?.Trim();

            await validator.ValidateAndThrowAsync(request, cancellationToken);

            bool leagueExists = await context.League.AnyAsync(l => l.Name == request.Name, cancellationToken);
            if (leagueExists)
                throw new ConflictException("League with this name already exists.");

            League league = new League
            {
                Name = request.Name!,
                Region = request.Region!,
                MaxNumberOfClubs = request.MaxNumberOfClubs!.Value
            };

            context.League.Add(league);
            await context.SaveChangesAsync(cancellationToken);
            return league.Id;
        }
    }
}
