using MediatR;

namespace Aviator.Application.Planes.UseCases.Commands;

public readonly record struct CreatePlaneCommand(string Name)
    : IRequest<CreatePlaneResponse>;
