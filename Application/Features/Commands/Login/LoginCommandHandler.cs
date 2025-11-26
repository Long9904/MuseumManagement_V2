using Application.Common.Exceptions;
using Application.Common.Options;
using Application.Common.Results;
using Application.DTOs;
using Domain.Interface.IRepository;
using Domain.Interface.IService;
using MediatR;
using Microsoft.Extensions.Options;

namespace Application.Features.Commands.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<LoginDTO>>
    {
        private readonly JwtSettings _jwt;
        private readonly ITokenService _tokens;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordService _passwordService;

        public LoginCommandHandler(
            IOptions<JwtSettings> jwt,
            ITokenService tokens,
            IUnitOfWork unitOfWork,
            IPasswordService passwordService)
        {
            _jwt = jwt.Value;
            _tokens = tokens;
            _unitOfWork = unitOfWork;
            _passwordService = passwordService;
        }

        public async Task<Result<LoginDTO>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _unitOfWork.UserRepository.GetAsync(u => u.Username == request.Username);
            if (user == null || !_passwordService.VerifyPassword(user.Password, request.Password))
            {
                throw new AuthenticationException("Invalid username or password");
            }

            // Generate token

            var accessExpUtc = DateTime.UtcNow.AddMinutes(_jwt.ExpireMinutes);
            var refreshExpUtc = DateTime.UtcNow.AddDays(_jwt.RefreshExpireDays);

            var accessToken = _tokens.CreateAccessToken(user, out accessExpUtc);
            var refreshToken = _tokens.CreateRefreshToken(out refreshExpUtc);

            // Store refresh token to redis
            await _tokens.StoreRefreshTokenAsync(user.Id.ToString(), refreshToken, refreshExpUtc);

            // Return result
            LoginDTO loginDTO = new LoginDTO
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
            return Result<LoginDTO>.Success(loginDTO, 200);

        }
    }
}
