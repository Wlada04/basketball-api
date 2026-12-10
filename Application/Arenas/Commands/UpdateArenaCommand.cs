using Application.Exceptions;
using FluentValidation;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Arenas.Commands
{
    public class UpdateArenaCommand : IRequest
    {
        public int Id { get; set; }
        public String? Name { get; set; } 
        public String? Country { get; set; }
        public String? City { get; set; }
        public int? Capacity { get; set; }
    }

    public class UpdateArenaCommandValidator : AbstractValidator<UpdateArenaCommand>
    {
        public UpdateArenaCommandValidator()
        {
            RuleFor(a => a.Id).GreaterThan(0).WithMessage("Id must be greater than zero.");
            RuleFor(a => a).Must(a => a.Name is not null || a.Country is not null || a.City is not null || a.Capacity is not null).WithMessage("At least one property must be provided.");
            RuleFor(a => a.Name).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Name can't be empty string.").MaximumLength(50).WithMessage("Name cannot exceed 50 characters.").When(a => a.Name is not null);
            RuleFor(a => a.Country).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Country can't be empty string.").MaximumLength(50).WithMessage("Country cannot exceed 50 characters.").When(a => a.Country is not null);
            RuleFor(a => a.City).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("City can't be empty string.").MaximumLength(50).WithMessage("City cannot exceed 50 characters.").When(a => a.City is not null);
            RuleFor(a => a.Capacity).GreaterThan(0).WithMessage("Capacity must be a number greater than zero.").When(a => a.Capacity is not null);
        }
    }

    public class UpdateArenaCommandHandler : IRequestHandler<UpdateArenaCommand>
    {
        private readonly BasketballContext context;
        private readonly IValidator<UpdateArenaCommand> validator;
        public UpdateArenaCommandHandler(BasketballContext context, IValidator<UpdateArenaCommand> validator)
        {
            this.context = context;
            this.validator = validator;
        } 
        public async Task Handle(UpdateArenaCommand request, CancellationToken cancellationToken)
        {
            request.Name = request.Name?.Trim();
            request.Country = request.Country?.Trim();
            request.City = request.City?.Trim();

            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var arena = await context.Arena.FindAsync([request.Id], cancellationToken);
            if (arena is null)
                throw new ArenaNotFoundException(request.Id);

            if(request.Name is not null)
            {
                bool arenaExists = await context.Arena.AnyAsync(a => a.Name == request.Name && a.Id != request.Id, cancellationToken);
                if (arenaExists)
                    throw new ConflictException("Arena with this name already exists.");
            }

            arena.Name = request.Name ?? arena.Name;
            arena.Country = request.Country ?? arena.Country;
            arena.City = request.City ?? arena.City;
            arena.Capacity = request.Capacity ?? arena.Capacity;

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
