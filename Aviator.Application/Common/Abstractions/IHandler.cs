namespace Aviator.Application.Common.Abstractions;

public interface IHandler<TRequest, TResponse>
    where TRequest : ICommand
    where TResponse : IResponse
{
    Task<TResponse> HandleAsync(TRequest command);
}
