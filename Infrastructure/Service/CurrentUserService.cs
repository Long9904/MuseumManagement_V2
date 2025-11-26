using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Domain.Interface.IService;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Service
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public string? UserId
        {
            get
            {
                var httpUser = _httpContextAccessor.HttpContext?.User;
                return httpUser?.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? httpUser?.FindFirstValue(JwtRegisteredClaimNames.Sub)
                    ?? throw new UnauthorizedAccessException();
            }
        }
    }
}
