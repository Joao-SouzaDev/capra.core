using capra.core.application.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace capra.core.webapi.Endpoints
{
    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/auth").WithTags("Authentication");

            group.MapPost("/login", async (LoginRequest request, IUsuarioService usuarioService) =>
            {
                var token = await usuarioService.AuthenticateAsync(request.Username, request.Password);
                if (token == null)
                {
                    return Results.Unauthorized();
                }
                return Results.Ok(new { Token = token });
            });
        }
    }

    public record LoginRequest(string Username, string Password);
}
