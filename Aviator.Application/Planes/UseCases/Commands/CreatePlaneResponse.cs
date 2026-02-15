using Aviator.Application.Common.Abstractions;

namespace Aviator.Application.Planes.UseCases.Commands;

public record CreatePlaneResponse(string Message) : IResponse;
