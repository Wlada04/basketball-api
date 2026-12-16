using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Domain;
using Application.Exceptions;
using Infrastructure.Services;

namespace Application.Auth.Command
{
    public class LoginCommand : IRequest<string>
    {
        public String? Username { get; set; }
        public String? Password { get; set; }
    }

    public class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(l => l.Username).Cascade(CascadeMode.Stop).NotNull().WithMessage("Username must be entered.").NotEmpty().WithMessage("Username can't be empty string.");
            RuleFor(l => l.Password).Cascade(CascadeMode.Stop).NotNull().WithMessage("Password must be entered.").NotEmpty().WithMessage("Password can't be empty string.");
        }
    }

    public class LoginCommandHandler : IRequestHandler<LoginCommand, string>
    {
        private readonly UserManager<User> userManager;
        private readonly IValidator<LoginCommand> validator;
        private readonly IJwtService jwtService;
        public LoginCommandHandler(UserManager<User> userManager, IValidator<LoginCommand> validator, IJwtService jwtService) {
            this.userManager = userManager;
            this.validator = validator;
            this.jwtService = jwtService;
        }
        public async Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var user = await userManager.FindByNameAsync(request.Username!);
            if (user is null)
                throw new AuthException();

            var result = await userManager.CheckPasswordAsync(user, request.Password!);
            if (!result)
                throw new AuthException();

            var userRoles = await userManager.GetRolesAsync(user);

            return jwtService.GenerateToken(user.UserName!, userRoles[0]);
        }
    }
}
