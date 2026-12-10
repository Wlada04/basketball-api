using MediatR;
using Domain;
using Infrastructure;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Application.Exceptions;


namespace Application.Arenas.Commands
{
    public class CreateArenaCommand : IRequest<int>
    {
        public String? Name { get; set; }
        public String? Country { get; set; }
        public String? City { get; set; }
        public int? Capacity { get; set; }
    }

    public class CreateArenaCommandValidator : AbstractValidator<CreateArenaCommand> 
    {
        public CreateArenaCommandValidator() 
        {
            RuleFor(a => a.Name).Cascade(CascadeMode.Stop).NotNull().WithMessage("Name isn't entered.").NotEmpty().WithMessage("Name can't be empty string.").MaximumLength(50).WithMessage("Name cannot exceed 50 characters.");
            RuleFor(a => a.Country).Cascade(CascadeMode.Stop).NotNull().WithMessage("Country isn't entered.").NotEmpty().WithMessage("Country can't be empty string.").MaximumLength(50).WithMessage("Country cannot exceed 50 characters.");
            RuleFor(a => a.City).Cascade(CascadeMode.Stop).NotNull().WithMessage("City isn't entered.").NotEmpty().WithMessage("City can't be empty string.").MaximumLength(50).WithMessage("City cannot exceed 50 characters.");
            RuleFor(a => a.Capacity).Cascade(CascadeMode.Stop).NotNull().WithMessage("Capacity isn't entered.").GreaterThan(0).WithMessage("Capacity must be a number greater than zero.");
        }

    }

    public class CreateArenaCommandHandler : IRequestHandler<CreateArenaCommand, int>
    {
        private readonly BasketballContext context;
        private readonly IValidator<CreateArenaCommand> validator;

        public CreateArenaCommandHandler(BasketballContext context, IValidator<CreateArenaCommand> validator) {
            this.context = context;
            this.validator = validator;
        }
        public async Task<int> Handle(CreateArenaCommand request, CancellationToken cancellationToken)
        {
            request.Name = request.Name?.Trim();
            request.Country = request.Country?.Trim();
            request.City = request.City?.Trim();

            await validator.ValidateAndThrowAsync(request, cancellationToken);

            bool arenaExists = await context.Arena.AnyAsync(a => a.Name == request.Name, cancellationToken);
            if (arenaExists)
                throw new ConflictException("Arena with this name already exists.");


            Arena arena = new Arena
            {
                Name = request.Name!,
                Country = request.Country!,
                City = request.City!,
                Capacity =  request.Capacity!.Value
            };

            context.Arena.Add(arena);
            await context.SaveChangesAsync(cancellationToken);
            return arena.Id;
        }
    }
}
