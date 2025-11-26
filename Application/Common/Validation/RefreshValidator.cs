using Application.Features.Commands.Refresh;
using FluentValidation;

namespace Application.Common.Validation
{
    public class RefreshValidator : AbstractValidator<RefreshCommand>
    {
        public RefreshValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty().WithMessage("Refresh token is null or expired");
        }
    }
}
