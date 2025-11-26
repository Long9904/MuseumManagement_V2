using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Application.Common.Options;
using Domain.Entities;
using Domain.Interface.IService;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;

namespace Infrastructure.Service
{
    public class TokenService : ITokenService
    {
        private readonly IConnectionMultiplexer _redis;
        private readonly JwtSettings _jwt;
        private readonly ICurrentUserService _currentUserService;

        public TokenService(IConnectionMultiplexer redis, IOptions<JwtSettings> jwtOptions, ICurrentUserService currentUserService)
        {
            _redis = redis;
            _jwt = jwtOptions.Value;
            _currentUserService = currentUserService;
        }

        public string CreateAccessToken(User user, out DateTime expUtc)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimsIdentity.DefaultRoleClaimType, user.Role.ToString()),
        };

            expUtc = DateTime.UtcNow.AddMinutes(_jwt.ExpireMinutes);

            var token = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: expUtc,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string CreateRefreshToken(out DateTime expUtc)
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);
            var refreshToken = Convert.ToBase64String(randomBytes);

            expUtc = DateTime.UtcNow.AddDays(_jwt.RefreshExpireDays);
            return refreshToken;
        }

        public async Task StoreRefreshTokenAsync(string userId, string refreshToken, DateTime refreshExpUtc)
        {
            var db = _redis.GetDatabase();
            var hash = Hash(refreshToken);
            var key = $"rt:{userId}:{hash}";
            var ttl = refreshExpUtc - DateTime.UtcNow;
            if (ttl <= TimeSpan.Zero) ttl = TimeSpan.FromMinutes(_jwt.RefreshExpireDays * 24 * 60);
            await db.StringSetAsync(key, "1", ttl);
        }

        public async Task<(bool isValid, string? userId)> ValidateAndRotateRefreshAsync(string refreshToken)
        {
            var db = _redis.GetDatabase();
            var hash = Hash(refreshToken);

            // find key in Redis (rt:{userId}:{hash})
            var server = _redis.GetServer(_redis.GetEndPoints().First());
            var keys = server.Keys(pattern: $"rt:*:{hash}").ToArray();

            if (keys.Length == 0) return (false, null);

            var key = keys.First();
            var parts = key.ToString().Split(':');
            var userId = parts[1]; // rt:{userId}:{hash}
            await db.KeyDeleteAsync(key);

            return (true, userId);
        }
        public async Task RemoveRefreshTokenAsync(string userId, string refreshToken)
        {
            var db = _redis.GetDatabase();
            var hash = Hash(refreshToken);
            var key = $"rt:{userId}:{hash}";
            await db.KeyDeleteAsync(key);
        }

        private static string Hash(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes); // UPPER HEX
        }



    

    }
}
