using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SendGrid;
using TodoApp.Api.Data;
using TodoApp.Api.Models;
using TodoApp.Api.Repositories;
using TodoApp.Api.Services;

namespace TodoApp.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<TodoDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<TodoDbContext>()
            .AddDefaultTokenProviders();

        return services;
    }

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtSecret = configuration["Jwt:Secret"]
            ?? throw new InvalidOperationException("JWT Secret is not configured.");
        var jwtIssuer = configuration["Jwt:Issuer"] ?? "TodoApp.Api";
        var jwtAudience = configuration["Jwt:Audience"] ?? "TodoApp.Mobile";

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtIssuer,
                    ValidAudience = jwtAudience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
                };
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var tokenService = context.HttpContext.RequestServices
                            .GetRequiredService<ITokenService>();
                        var jti = context.Principal?.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
                        if (jti is not null && await tokenService.IsAccessTokenRevokedAsync(jti))
                        {
                            context.Fail("Token has been revoked.");
                        }
                    }
                };
            });

        services.AddAuthorization();

        return services;
    }

    public static IServiceCollection AddApiRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.AddFixedWindowLimiter("login", limiterOptions =>
            {
                limiterOptions.PermitLimit = 5;
                limiterOptions.Window = TimeSpan.FromMinutes(5);
                limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                limiterOptions.QueueLimit = 0;
            });
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        });

        return services;
    }

    public static IServiceCollection AddEmailSender(
        this IServiceCollection services,
        IConfiguration configuration,
        bool isDevelopment)
    {
        if (isDevelopment)
        {
            var smtpHost = configuration["Smtp:Host"] ?? "localhost";
            var smtpPort = int.Parse(configuration["Smtp:Port"] ?? "1025");
            var smtpFromEmail = configuration["Smtp:FromEmail"] ?? "noreply@todoapp.local";
            var smtpFromName = configuration["Smtp:FromName"] ?? "TodoApp";

            services.AddSingleton<IEmailSender>(
                new SmtpEmailSender(smtpHost, smtpPort, smtpFromEmail, smtpFromName));
        }
        else
        {
            var sendGridApiKey = configuration["SendGrid:ApiKey"] ?? string.Empty;
            var sendGridFromEmail = configuration["SendGrid:FromEmail"] ?? string.Empty;
            var sendGridFromName = configuration["SendGrid:FromName"] ?? "TodoApp";

            services.AddSingleton<IEmailSender>(provider =>
                new SendGridEmailSender(
                    new SendGridClient(sendGridApiKey),
                    sendGridFromEmail,
                    sendGridFromName,
                    provider.GetRequiredService<ILogger<SendGridEmailSender>>()));
        }

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddHealthChecks();

        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ITodoRepository, TodoRepository>();
        services.AddScoped<ITodoService, TodoService>();
        services.AddScoped<ITagRepository, TagRepository>();
        services.AddScoped<ITagService, TagService>();
        services.AddScoped<ISubtaskRepository, SubtaskRepository>();
        services.AddScoped<ISubtaskService, SubtaskService>();
        services.AddScoped<IShareRepository, ShareRepository>();
        services.AddScoped<IShareService, ShareService>();
        services.AddScoped<ICommentRepository, CommentRepository>();
        services.AddScoped<ICommentService, CommentService>();

        return services;
    }
}
