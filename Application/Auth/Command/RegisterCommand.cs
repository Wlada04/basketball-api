using FluentValidation;
using MediatR;
using Domain;
using Microsoft.AspNetCore.Identity;
using Infrastructure;
using Application.Exceptions;

namespace Application.Auth.Command
{
    public class RegisterCommand : IRequest
    {
        public String? FirstName { get; set; }
        public String? LastName { get; set; }
        public String? Username { get; set; }
        public String? Email { get; set; }
        public String? Password { get; set; }
    }

    public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterCommandValidator()
        {
            RuleFor(r => r.FirstName).Cascade(CascadeMode.Stop).NotNull().WithMessage("FirstName must be entered.").NotEmpty().WithMessage("FirstName can't be empty string.").MaximumLength(50).WithMessage("FirstName cannot exceed 50 characters.");
            RuleFor(r => r.LastName).Cascade(CascadeMode.Stop).NotNull().WithMessage("LastName must be entered.").NotEmpty().WithMessage("LastName can't be empty string.").MaximumLength(50).WithMessage("LastName cannot exceed 50 characters.");
            RuleFor(r => r.Username).Cascade(CascadeMode.Stop).NotNull().WithMessage("Username must be entered.").NotEmpty().WithMessage("Username can't be empty string.").MaximumLength(256).WithMessage("Username cannot exceed 256 characters.").Matches(@"^[a-zA-Z0-9._@+-]+\z").WithMessage("Username contains invalid characters.");
            RuleFor(r => r.Email).Cascade(CascadeMode.Stop).NotNull().WithMessage("Email must be entered.").NotEmpty().WithMessage("Email can't be empty string.").EmailAddress().WithMessage("Invalid email format.").MaximumLength(256).WithMessage("Email cannot exceed 256 characters.");
            RuleFor(r => r.Password)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("Password must be entered.")
            .NotEmpty().WithMessage("Password can't be empty string.")
            .MinimumLength(6).WithMessage("Password must contain at least 6 characters.")
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit.")
            .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character.");
            
        }
    }

    public class RegisterCommandHandler : IRequestHandler<RegisterCommand>
    {
        private readonly UserManager<User> userManager;
        private readonly IValidator<RegisterCommand> validator;
        private readonly BasketballContext context;
        public RegisterCommandHandler(UserManager<User> userManager, IValidator<RegisterCommand> validator, BasketballContext context)
        {
            this.userManager = userManager;
            this.validator = validator;
            this.context = context;
        }

        public async Task Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            User newUser = new User
            {
                FirstName = request.FirstName!,
                LastName = request.LastName!,
                UserName = request.Username!,
                Email = request.Email!
            };

            if (await userManager.FindByNameAsync(request.Username!) is not null)
                throw new ConflictException("Username already exists.");

            if (await userManager.FindByEmailAsync(request.Email!) is not null)
                throw new ConflictException("Email already exists.");

            using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

            var result = await userManager.CreateAsync(newUser, request.Password!);
            if (!result.Succeeded)
                throw new InvalidOperationException("Failed to create new user.");

            result = await userManager.AddToRoleAsync(newUser, "Reader");
            if (!result.Succeeded)
                throw new InvalidOperationException("Failed to assign role to new user.");

            await transaction.CommitAsync(cancellationToken);
        }
    }
}
