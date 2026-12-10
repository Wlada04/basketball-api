using Application.Exceptions;
using Domain;
using FluentValidation;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Clubs.Commands
{
    public class CreateClubCommand : IRequest<int>
    {
        public String? Name { get; set; }
        public String? Country { get; set; }
        public String? City { get; set; }
    }

    public class CreateClubCommandValidator : AbstractValidator<CreateClubCommand>
    {
        public CreateClubCommandValidator()
        {
            RuleFor(c => c.Name).Cascade(CascadeMode.Stop).NotNull().WithMessage("Name must be entered.").NotEmpty().WithMessage("Name can't be empty string.").MaximumLength(50).WithMessage("Name cannot exceed 50 characters.");
            RuleFor(c => c.Country).Cascade(CascadeMode.Stop).NotNull().WithMessage("Country must be entered.").NotEmpty().WithMessage("Country can't be empty string.").MaximumLength(50).WithMessage("Country cannot exceed 50 characters.");
            RuleFor(c => c.City).Cascade(CascadeMode.Stop).NotNull().WithMessage("City must be entered.").NotEmpty().WithMessage("City can't be empty string.").MaximumLength(50).WithMessage("City cannot exceed 50 characters.");
        }
    }

    public class CreateClubCommandHandler : IRequestHandler<CreateClubCommand, int>
    {
        private readonly BasketballContext context;
        private readonly IValidator<CreateClubCommand> validator;
        public CreateClubCommandHandler(BasketballContext context, IValidator<CreateClubCommand> validator)
        {
            this.context = context;
            this.validator = validator;
        }
        public async Task<int> Handle(CreateClubCommand request, CancellationToken cancellationToken)
        {
            request.Name = request.Name?.Trim();
            request.Country = request.Country?.Trim();
            request.City = request.City?.Trim();

            await validator.ValidateAndThrowAsync(request, cancellationToken);

            bool clubExists = await context.Club.AnyAsync(c => c.Name == request.Name, cancellationToken);
            if (clubExists)
                throw new ConflictException("Club with this name already exists.");

            Club club = new Club
            {
                Name = request.Name!,
                Country = request.Country!,
                City = request.City!
            };

            context.Club.Add(club);
            await context.SaveChangesAsync(cancellationToken);
            return club.Id;
        }
    }
}
