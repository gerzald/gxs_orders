using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace gxs.core.Web;

public sealed class SimulatedBearerAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "Bearer";

    public SimulatedBearerAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string? header = Request.Headers.Authorization.ToString();

        if (string.IsNullOrWhiteSpace(header)
            || !header.StartsWith(SchemeName + " ", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        string token = header[(SchemeName.Length + 1)..].Trim();
        if (token.Length == 0)
            return Task.FromResult(AuthenticateResult.Fail("Token Bearer vacío."));

        // Simulacion
        ClaimsIdentity identity = new([new Claim(ClaimTypes.Name, "simulated-user")], SchemeName);
        AuthenticationTicket ticket = new(new ClaimsPrincipal(identity), SchemeName);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    protected override async Task HandleChallengeAsync1(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status401Unauthorized;
        Response.Headers.WWWAuthenticate = SchemeName;
        await Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status401Unauthorized,
            Title = "Token Bearer requerido."
        });
    }
}

public static class SimulatedBearerAuthenticationExtensions
{
    public static IServiceCollection AddSimulatedBearerAuthentication(this IServiceCollection services)
    {
        services
            .AddAuthentication(SimulatedBearerAuthenticationHandler.SchemeName)
            .AddScheme<AuthenticationSchemeOptions, SimulatedBearerAuthenticationHandler>(
                SimulatedBearerAuthenticationHandler.SchemeName, null);
        services.AddAuthorization();
        return services;
    }
}
