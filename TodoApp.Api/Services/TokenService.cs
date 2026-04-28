using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TodoApp.Api.Data;
using TodoApp.Api.Models;

namespace TodoApp.Api.Services;

public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;
    private readonly TodoDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;

    public TokenService(IConfiguration configuration, TodoDbContext dbContext, UserManager<ApplicationUser> userManager)
    {
        _configuration = configuration;
        _dbContext = dbContext;
        _userManager = userManager;
    }

    public (string token, DateTime expiresAt) GenerateAccessToken(ApplicationUser user)
    {
        var secret = _configuration["Jwt:Secret"]!;
        var issuer = _configuration["Jwt:Issuer"]!;
        var audience = _configuration["Jwt:Audience"]!;
        var accessTokenMinutes = int.Parse(_configuration["Jwt:AccessTokenMinutes"] ?? "15");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddMinutes(accessTokenMinutes);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }

    public async Task<RefreshToken> CreateRefreshTokenAsync(string userId)
    {
        var tokenBytes = RandomNumberGenerator.GetBytes(64);
        var refreshToken = new RefreshToken
        {
            Token = Convert.ToBase64String(tokenBytes),
            UserId = userId,
            ExpiresAt = DateTime.UtcNow.AddDays(30),
            IsRevoked = false,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.RefreshTokens.Add(refreshToken);
        await _dbContext.SaveChangesAsync();

        return refreshToken;
    }

    public async Task<(ApplicationUser user, string accessToken, DateTime accessTokenExpiresAt, RefreshToken newRefreshToken)?> RefreshAsync(string oldRefreshToken)
    {
        var stored = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(t => t.Token == oldRefreshToken);

        if (stored is null || stored.IsRevoked || stored.ExpiresAt <= DateTime.UtcNow)
        {
            return null;
        }

        var user = await _userManager.FindByIdAsync(stored.UserId);
        if (user is null)
        {
            return null;
        }

        stored.IsRevoked = true;

        var newTokenBytes = RandomNumberGenerator.GetBytes(64);
        var newRefreshToken = new RefreshToken
        {
            Token = Convert.ToBase64String(newTokenBytes),
            UserId = stored.UserId,
            ExpiresAt = DateTime.UtcNow.AddDays(30),
            IsRevoked = false,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.RefreshTokens.Add(newRefreshToken);
        await _dbContext.SaveChangesAsync();

        var (accessToken, accessTokenExpiresAt) = GenerateAccessToken(user);

        return (user, accessToken, accessTokenExpiresAt, newRefreshToken);
    }

    public async Task RevokeAsync(string jti, string refreshToken)
    {
        var accessTokenMinutes = int.Parse(_configuration["Jwt:AccessTokenMinutes"] ?? "15");

        _dbContext.RevokedTokens.Add(new RevokedToken
        {
            Jti = jti,
            ExpiresAt = DateTime.UtcNow.AddMinutes(accessTokenMinutes)
        });

        var stored = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(t => t.Token == refreshToken);

        if (stored is not null)
        {
            stored.IsRevoked = true;
        }

        await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> IsAccessTokenRevokedAsync(string jti)
    {
        return await _dbContext.RevokedTokens
            .AnyAsync(t => t.Jti == jti && t.ExpiresAt > DateTime.UtcNow);
    }
}
