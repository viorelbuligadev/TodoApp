using TodoApp.Api.Models;

namespace TodoApp.Api.Services;

public interface ITokenService
{
    (string token, DateTime expiresAt) GenerateAccessToken(ApplicationUser user);

    Task<RefreshToken> CreateRefreshTokenAsync(string userId);

    Task<(ApplicationUser user, string accessToken, DateTime accessTokenExpiresAt, RefreshToken newRefreshToken)?> RefreshAsync(string oldRefreshToken);

    Task RevokeAsync(string jti, string refreshToken);

    Task<bool> IsAccessTokenRevokedAsync(string jti);
}
