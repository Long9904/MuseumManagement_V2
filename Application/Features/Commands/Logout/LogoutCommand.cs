using Application.Common.Results;
using MediatR;

namespace Application.Features.Commands.Logout
{
    public record LogoutCommand(string RefreshToken) : IRequest<Result<string>>;
}
