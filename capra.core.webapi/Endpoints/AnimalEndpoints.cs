using capra.core.application.DTOs;
using capra.core.application.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace capra.core.webapi.Endpoints
{
    public static class AnimalEndpoints
    {
        public static void MapAnimalEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/animais").WithTags("Animais");

            group.MapGet("/", async (IAnimalService animalService) =>
            {
                var animais = await animalService.GetAllAnimalsAsync();
                return Results.Ok(animais);
            }).RequireAuthorization();

            group.MapGet("/{id}", async (int id, IAnimalService animalService) =>
            {
                var animal = await animalService.GetAnimalByIdAsync(id);
                return animal is not null ? Results.Ok(animal) : Results.NotFound();
            }).RequireAuthorization();

            group.MapPost("/", async (AnimalDTO animalDto, IAnimalService animalService) =>
            {
                var createdAnimal = await animalService.CreateAnimalAsync(animalDto);
                return Results.Created($"/api/animais/{createdAnimal.Id}", createdAnimal);
            }).RequireAuthorization();

            group.MapPut("/{id}", async (int id, AnimalDTO animalDto, IAnimalService animalService) =>
            {
                if (id != animalDto.Id) return Results.BadRequest();
                await animalService.UpdateAnimalAsync(animalDto);
                return Results.NoContent();
            }).RequireAuthorization();

            group.MapDelete("/{id}", async (int id, IAnimalService animalService) =>
            {
                await animalService.DeleteAnimalAsync(id);
                return Results.NoContent();
            }).RequireAuthorization();
        }
    }
}
