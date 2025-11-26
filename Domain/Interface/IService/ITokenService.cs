using Domain.Entities;

namespace Domain.Interface.IService
{
    public interface ITokenService
    {
        string CreateAccessToken(User user, out DateTime expUtc);
        string CreateRefreshToken(out DateTime expUtc);
        Task StoreRefreshTokenAsync(string userId, string refreshToken, DateTime refreshExpUtc);
        Task<(bool isValid, string? userId)> ValidateAndRotateRefreshAsync(string refreshToken);
        Task RemoveRefreshTokenAsync(string userId, string refreshToken);
    }
}
