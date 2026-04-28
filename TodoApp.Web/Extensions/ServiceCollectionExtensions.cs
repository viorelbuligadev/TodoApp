using Azure.Extensions.AspNetCore.DataProtection.Blobs;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using TodoApp.Web.Services;

namespace TodoApp.Web.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCookieAuth(this IServiceCollection services)
    {
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/Login";
                options.SlidingExpiration = true;
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                options.Events = new CookieAuthenticationEvents
                {
                    OnValidatePrincipal = async context =>
                    {
                        var expiryStr = context.Principal?.FindFirst("access_token_expiry")?.Value;

                        if (!DateTime.TryParse(expiryStr, null, System.Globalization.DateTimeStyles.RoundtripKind, out var expiry))
                        {
                            return;
                        }

                        if (expiry > DateTime.UtcNow.AddMinutes(2))
                        {
                            return;
                        }

                        var refreshToken = context.Principal?.FindFirst("refresh_token")?.Value;

                        if (refreshToken is null)
                        {
                            context.RejectPrincipal();
                            return;
                        }

                        var httpClientFactory = context.HttpContext.RequestServices.GetRequiredService<IHttpClientFactory>();
                        var httpClient = httpClientFactory.CreateClient("api");

                        var response = await httpClient.PostAsJsonAsync("/api/auth/refresh", new { RefreshToken = refreshToken });

                        if (!response.IsSuccessStatusCode)
                        {
                            context.RejectPrincipal();
                            return;
                        }

                        var newTokens = await response.Content.ReadFromJsonAsync<ApiTokenResponse>();

                        if (newTokens is null)
                        {
                            context.RejectPrincipal();
                            return;
                        }

                        var claims = new List<System.Security.Claims.Claim>
                        {
                            new(System.Security.Claims.ClaimTypes.NameIdentifier, newTokens.UserId),
                            new(System.Security.Claims.ClaimTypes.Name, newTokens.Email),
                            new(System.Security.Claims.ClaimTypes.Email, newTokens.Email),
                            new("access_token", newTokens.AccessToken),
                            new("refresh_token", newTokens.RefreshToken),
                            new("access_token_expiry", newTokens.AccessTokenExpiresAt.ToString("O"))
                        };

                        var identity = new System.Security.Claims.ClaimsIdentity(
                            claims, CookieAuthenticationDefaults.AuthenticationScheme);

                        context.ReplacePrincipal(new System.Security.Claims.ClaimsPrincipal(identity));
                        context.ShouldRenew = true;
                    }
                };
            });

        return services;
    }

    public static IServiceCollection AddApiHttpClients(this IServiceCollection services, IConfiguration configuration)
    {
        var apiBaseUrl = configuration["Api:BaseUrl"] ?? "http://localhost:8081";

        services.AddHttpClient("api", client =>
        {
            client.BaseAddress = new Uri(apiBaseUrl);
        });

        services.AddHttpClient<IAuthApiClient, AuthApiClient>(client =>
        {
            client.BaseAddress = new Uri(apiBaseUrl);
        });

        services.AddHttpClient<ITodoApiClient, TodoApiClient>(client =>
        {
            client.BaseAddress = new Uri(apiBaseUrl);
        });

        services.AddHttpClient<ITagApiClient, TagApiClient>(client =>
        {
            client.BaseAddress = new Uri(apiBaseUrl);
        });

        services.AddHttpClient<IShareApiClient, ShareApiClient>(client =>
        {
            client.BaseAddress = new Uri(apiBaseUrl);
        });

        services.AddHttpClient<ISubtaskApiClient, SubtaskApiClient>(client =>
        {
            client.BaseAddress = new Uri(apiBaseUrl);
        });

        services.AddHttpClient<ICommentApiClient, CommentApiClient>(client =>
        {
            client.BaseAddress = new Uri(apiBaseUrl);
        });

        return services;
    }

    public static IServiceCollection AddDataProtectionStorage(this IServiceCollection services, IConfiguration configuration)
    {
        var storageConnection = configuration["DataProtection:StorageConnectionString"];
        var keysPath = configuration["DataProtection:KeysPath"];
        var dataProtectionBuilder = services.AddDataProtection().SetApplicationName("TodoApp");

        if (!string.IsNullOrEmpty(storageConnection))
        {
            var blobClient = new BlobClient(storageConnection, "dataprotection", "keys.xml");
            dataProtectionBuilder.PersistKeysToAzureBlobStorage(blobClient);
        }
        else if (!string.IsNullOrEmpty(keysPath))
        {
            dataProtectionBuilder.PersistKeysToFileSystem(new DirectoryInfo(keysPath));
        }

        return services;
    }
}
