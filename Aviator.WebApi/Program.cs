using Aviator.Application;
using Aviator.Application.Planes.UseCases.Commands;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();

var app = builder.Build();

app.MapPost(
    "api/v1/planes",
    async (ISender handler, CreatePlaneCommand command) =>
    {
        var response = await handler.Send(command);
        return Results.Created("/v1/planes", response);
    });

app.Run();
