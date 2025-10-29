using capra.core.application.DTOs;
using capra.core.application.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace capra.core.webapi.Endpoints
{
    public static class AdocaoEndpoints
    {
        public static void MapAdocaoEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/adocoes").WithTags("Adocoes");

            group.MapGet("/", async (IAdocaoService adocaoService) =>
            {
                var adocoes = await adocaoService.GetAllAdoceosAsync();
                return Results.Ok(adocoes);
            }).RequireAuthorization();

            group.MapGet("/{id}", async (int id, IAdocaoService adocaoService) =>
            {
                var adocao = await adocaoService.GetAdocaoByIdAsync(id);
                return adocao is not null ? Results.Ok(adocao) : Results.NotFound();
            }).RequireAuthorization();

            group.MapPost("/", async (AdocaoDTO adocaoDto, IAdocaoService adocaoService) =>
            {
                var createdAdocao = await adocaoService.CreateAdocaoAsync(adocaoDto);
                return Results.Created($"/api/adocoes/{createdAdocao.Id}", createdAdocao);
            }).RequireAuthorization();

            group.MapPut("/{id}", async (int id, AdocaoDTO adocaoDto, IAdocaoService adocaoService) =>
            {
                if (id != adocaoDto.Id) return Results.BadRequest();
                await adocaoService.UpdateAdocaoAsync(adocaoDto);
                return Results.NoContent();
            }).RequireAuthorization();

            group.MapDelete("/{id}", async (int id, IAdocaoService adocaoService) =>
            {
                await adocaoService.DeleteAdocaoAsync(id);
                return Results.NoContent();
            }).RequireAuthorization();
        }
    }
}
