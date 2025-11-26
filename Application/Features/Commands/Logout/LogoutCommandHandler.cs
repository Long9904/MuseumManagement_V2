using System.Security.Authentication;
using Application.Common.Results;
using Domain.Interface.IService;
using MediatR;

namespace Application.Features.Commands.Logout
{
    public class LogoutCommandHandler : IRequestHandler<LogoutCommand, Result<string>>
    {
        private readonly ITokenService _tokens;
        private readonly ICurrentUserService _currentUser;

        public LogoutCommandHandler(ITokenService tokens, ICurrentUserService currentUserService)
        {
            _tokens = tokens;
            _currentUser = currentUserService;
        }
        public async Task<Result<string>> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId == null) throw new AuthenticationException("User not found");
            await _tokens.RemoveRefreshTokenAsync(userId, request.RefreshToken);
            return Result<string>.Success("Logged out successfully");
        }
    }
}
