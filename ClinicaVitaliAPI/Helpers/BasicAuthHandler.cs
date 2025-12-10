using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;

namespace ClinicaVitaliAPI.Helpers
{
    public class BasicAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    { 
        public BasicAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder
        ) : base(options, logger, encoder)
        {
        }


        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.ContainsKey("Authorization"))
                return Task.FromResult(AuthenticateResult.Fail("Falta el header Authorization"));

            var authHeader = Request.Headers["Authorization"].ToString();

            if (!authHeader.StartsWith("Basic "))
                return Task.FromResult(AuthenticateResult.Fail("Formato inválido"));

            var encoded = authHeader.Substring("Basic ".Length).Trim();
            var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
            var parts = decoded.Split(':');

            if (parts.Length != 2)
                return Task.FromResult(AuthenticateResult.Fail("Header incorrecto"));

            var username = parts[0];
            var password = parts[1];

            // 🔐 Usuario y contraseña para tu documento técnico:
            if (username != "admin" || password != "1234")
                return Task.FromResult(AuthenticateResult.Fail("Credenciales incorrectas"));

            var claims = new[] { new Claim(ClaimTypes.Name, username) };
            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);

            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name)));
        }
    }
}
