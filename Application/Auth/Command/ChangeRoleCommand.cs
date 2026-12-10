using FluentValidation;
using MediatR;
using Domain;
using Microsoft.AspNetCore.Identity;
using Application.Exceptions;
using Infrastructure;

namespace Application.Auth.Command
{
    public class ChangeRoleCommand : IRequest
    {
        public String? Username { get; set; }
        public String? Role { get; set; }
    }

    public class ChangeRoleCommandValidator : AbstractValidator<ChangeRoleCommand>
    {
        public ChangeRoleCommandValidator()
        {
            RuleFor(cr => cr.Username).Cascade(CascadeMode.Stop).NotNull().WithMessage("Username must be entered.").NotEmpty().WithMessage("Username can't be empty string.");
            RuleFor(cr => cr.Role).Cascade(CascadeMode.Stop).NotNull().WithMessage("Role must be entered.").Must(role => role == "Reader" || role == "Admin").WithMessage("Role must be Reader or Admin"); 
        }
    }

    public class ChangeRoleCommandHandler : IRequestHandler<ChangeRoleCommand>
    {
        private readonly UserManager<User> userManager;
        private readonly IValidator<ChangeRoleCommand> validator;
        private readonly BasketballContext context;
        public ChangeRoleCommandHandler(UserManager<User> userManager, IValidator<ChangeRoleCommand> validator, BasketballContext context)
        {
            this.userManager = userManager;
            this.validator = validator;
            this.context = context;
        }
        public async Task Handle(ChangeRoleCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var user = await userManager.FindByNameAsync(request.Username!);
            if (user is null)
                throw new UserNotFoundException(request.Username!);

            var roles = await userManager.GetRolesAsync(user);

            if (roles[0].Equals(request.Role))
                return;

            if (roles[0].Equals("Admin"))
            {
                var admins = await userManager.GetUsersInRoleAsync("Admin");

                if (admins.Count <=1)
                    throw new ConflictException("Can't change role of the last Admin.");
            }

            using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

            var result = await userManager.RemoveFromRoleAsync(user, roles[0]);
            if (!result.Succeeded)
                throw new InvalidOperationException("Failed to remove user role.");

            result = await userManager.AddToRoleAsync(user, request.Role!);
            if (!result.Succeeded)
                throw new InvalidOperationException("Failed to add user role");

            await transaction.CommitAsync(cancellationToken);
        }
    }
}
