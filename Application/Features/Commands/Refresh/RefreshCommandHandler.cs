using Application.Common.Exceptions;
using Application.Common.Options;
using Application.Common.Results;
using Application.DTOs;
using Domain.Interface.IRepository;
using Domain.Interface.IService;
using MediatR;
using Microsoft.Extensions.Options;

namespace Application.Features.Commands.Refresh
{
    public class RefreshCommandHandler : IRequestHandler<RefreshCommand, Result<LoginDTO>>
    {
        private readonly JwtSettings _jwt;
        private readonly ITokenService _tokens;
        private readonly ICurrentUserService _currentUser;
        private readonly IUnitOfWork _unitOfWork;

        public RefreshCommandHandler(IOptions<JwtSettings> jwt, 
                                     ITokenService tokens, 
                                     ICurrentUserService currentUserService, 
                                     IUnitOfWork unitOfWork)
        {
            _jwt = jwt.Value;
            _tokens = tokens;
            _currentUser = currentUserService;
            _unitOfWork = unitOfWork;

        }
        public async Task<Result<LoginDTO>> Handle(RefreshCommand request, CancellationToken cancellationToken)
        {
            // 1. Validate refresh token trong Redis (và rotate)
            var (isValid, userId) = await _tokens.ValidateAndRotateRefreshAsync(request.RefreshToken);
            if (!isValid || string.IsNullOrEmpty(userId))
            {
                throw new AuthenticationException("Refresh token is invalid");
            }

            // 2. Load user từ DB
            var user = await _unitOfWork.UserRepository.GetAsync(u => u.Id == userId);
            if (user == null)
            {
                throw new NotFoundException("User id is wrong");
            }

            // 3. Sinh access & refresh token mới
            var accessExpUtc = DateTime.UtcNow.AddMinutes(_jwt.ExpireMinutes);
            var refreshExpUtc = DateTime.UtcNow.AddDays(_jwt.RefreshExpireDays);

            var accessToken = _tokens.CreateAccessToken(user, out accessExpUtc);
            var refreshToken = _tokens.CreateRefreshToken(out refreshExpUtc);

            // 4. Store refresh token mới vào Redis
            await _tokens.StoreRefreshTokenAsync(user.Id.ToString(), refreshToken, refreshExpUtc);

            // 5. Trả về DTO
            var loginDTO = new LoginDTO
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };

            return Result<LoginDTO>.Success(loginDTO, 200);
        }
    }
}
