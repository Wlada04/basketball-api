using Application.Exceptions;
using FluentValidation;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Arenas.Commands
{
    public class DeleteArenaCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteArenaCommandValidator : AbstractValidator<DeleteArenaCommand>
    {
        public DeleteArenaCommandValidator()
        {
            RuleFor(a => a.Id).GreaterThan(0).WithMessage("Id must be greater than zero.");
        }
    }

    public class DeleteArenaCommandHandler : IRequestHandler<DeleteArenaCommand>
    {
        private readonly BasketballContext context;
        private readonly IValidator<DeleteArenaCommand> validator;
        public DeleteArenaCommandHandler(BasketballContext context, IValidator<DeleteArenaCommand> validator)
        {
            this.context = context;
            this.validator = validator;
        }
        public async Task Handle(DeleteArenaCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var arena = await context.Arena.FindAsync([request.Id], cancellationToken);
            if (arena is null)
                throw new ArenaNotFoundException(request.Id);

            bool hasGames = await context.Game.AnyAsync(g => g.ArenaId == request.Id, cancellationToken);
            if (hasGames)
                throw new ConflictException("Arena cannot be deleted because it has associated games.");

            context.Arena.Remove(arena);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
