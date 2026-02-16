using MediatR;

namespace Aviator.Application.Planes.UseCases.Commands;

public sealed class CreatePlaneCommandHandler :
    IRequestHandler<CreatePlaneCommand, CreatePlaneResponse>
{
    public async Task<CreatePlaneResponse> Handle(
        CreatePlaneCommand command,
        CancellationToken cancellationToken = default)
    {
        await Task.Delay(10);
        return new CreatePlaneResponse("Plane created.");
    }
}
