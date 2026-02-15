using Aviator.Application.Common.Abstractions;

namespace Aviator.Application.Planes.UseCases.Commands;

public record CreatePlaneCommand(string Name) : ICommand;
