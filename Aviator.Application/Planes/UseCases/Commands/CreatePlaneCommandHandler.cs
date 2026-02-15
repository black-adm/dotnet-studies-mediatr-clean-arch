using Aviator.Application.Common.Abstractions;

namespace Aviator.Application.Planes.UseCases.Commands;

public sealed class CreatePlaneCommandHandler :
    IHandler<CreatePlaneCommand, CreatePlaneResponse>
{
    public async Task<CreatePlaneResponse> HandleAsync(CreatePlaneCommand command)
    {
        await Task.Delay(10);
        return new CreatePlaneResponse("Plane created.");
    }
}
