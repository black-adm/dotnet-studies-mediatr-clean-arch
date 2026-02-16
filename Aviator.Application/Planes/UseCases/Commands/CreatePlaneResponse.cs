using MediatR;

namespace Aviator.Application.Planes.UseCases.Commands;

public readonly record struct CreatePlaneResponse(string Message) : IRequest;
