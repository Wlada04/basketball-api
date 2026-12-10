using FluentValidation;
using Infrastructure;
using MediatR;
using Application.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Application.Clubs.Commands
{
    public class UpdateClubCommand : IRequest
    {
        public int Id { get; set; }
        public String? Name { get; set; }
        public String? Country { get; set; } 
        public String? City { get; set; } 
    }

    public class UpdateClubCommandValidator : AbstractValidator<UpdateClubCommand>
    {
        public UpdateClubCommandValidator()
        {
            RuleFor(c => c.Id).GreaterThan(0).WithMessage("Id must be greater than zero.");
            RuleFor(c => c).Must(c => c.Name is not null || c.Country is not null || c.City is not null).WithMessage("At least one property must be provided.");
            RuleFor(c => c.Name).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Name can't be empty string.").MaximumLength(50).WithMessage("Name cannot exceed 50 characters.").When(c => c.Name is not null);
            RuleFor(c => c.Country).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Country can't be empty string.").MaximumLength(50).WithMessage("Country cannot exceed 50 characters.").When(c => c.Country is not null);
            RuleFor(c => c.City).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("City can't be empty string.").MaximumLength(50).WithMessage("City cannot exceed 50 characters.").When(c => c.City is not null);
        }
    }

    public class UpdateClubCommandHandler : IRequestHandler<UpdateClubCommand>
    {
        private readonly BasketballContext context;
        private readonly IValidator<UpdateClubCommand> validator;
        public UpdateClubCommandHandler(BasketballContext context, IValidator<UpdateClubCommand> validator)
        {
            this.context = context;
            this.validator = validator;
        }

        public async Task Handle(UpdateClubCommand request, CancellationToken cancellationToken)
        {
            request.Name = request.Name?.Trim();
            request.Country = request.Country?.Trim();
            request.City = request.City?.Trim();

            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var club = await context.Club.FindAsync([request.Id],cancellationToken);
            if (club is null)
                throw new ClubNotFoundException(request.Id);

            if (request.Name is not null)
            {
                bool clubExists = await context.Club.AnyAsync(c => c.Name == request.Name && c.Id != request.Id, cancellationToken);
                if (clubExists)
                    throw new ConflictException("Club with this name already exists.");
            }

            club.Name = request.Name ?? club.Name;
            club.Country = request.Country ?? club.Country;
            club.City = request.City ?? club.City;

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
