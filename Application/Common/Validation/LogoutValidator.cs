using Application.Features.Commands.Logout;
using FluentValidation;

namespace Application.Common.Validation
{
    public class LogoutValidator : AbstractValidator<LogoutCommand>
    {
        public LogoutValidator()
        {
            RuleFor(x => x.RefreshToken).NotNull().WithMessage("Logout request cannot be null.");
        }
    }
}
