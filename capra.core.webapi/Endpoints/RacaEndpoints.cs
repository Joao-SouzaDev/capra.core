using capra.core.application.DTOs;
using capra.core.application.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace capra.core.webapi.Endpoints
{
    public static class RacaEndpoints
    {
        public static void MapRacaEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/racas").WithTags("Racas");

            group.MapGet("/", async (IRacaService racaService) =>
            {
                var racas = await racaService.GetAllRacasAsync();
                return Results.Ok(racas);
            }).RequireAuthorization();

            group.MapGet("/{id}", async (int id, IRacaService racaService) =>
            {
                var raca = await racaService.GetRacaByIdAsync(id);
                return raca is not null ? Results.Ok(raca) : Results.NotFound();
            }).RequireAuthorization();

            group.MapPost("/", async (RacaDTO racaDto, IRacaService racaService) =>
            {
                var createdRaca = await racaService.CreateRacaAsync(racaDto);
                return Results.Created($"/api/racas/{createdRaca.Id}", createdRaca);
            }).RequireAuthorization();

            group.MapPut("/{id}", async (int id, RacaDTO racaDto, IRacaService racaService) =>
            {
                if (id != racaDto.Id) return Results.BadRequest();
                await racaService.UpdateRacaAsync(racaDto);
                return Results.NoContent();
            }).RequireAuthorization();

            group.MapDelete("/{id}", async (int id, IRacaService racaService) =>
            {
                await racaService.DeleteRacaAsync(id);
                return Results.NoContent();
            }).RequireAuthorization();
        }
    }
}
