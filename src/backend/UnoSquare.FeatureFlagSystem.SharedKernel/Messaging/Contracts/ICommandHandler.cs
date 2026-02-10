using MediatR;
using UnoSquare.FeatureFlagSystem.SharedKernel.Returns;

namespace UnoSquare.FeatureFlagSystem.SharedKernel.Messaging.Contracts;

public interface ICommandHandler<TCommand> : IRequestHandler<TCommand, Result>
    where TCommand : ICommand
{
}

public interface ICommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, Result<TResponse>>
    where TCommand : ICommand<TResponse>
{
}
