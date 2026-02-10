using MediatR;
using UnoSquare.FeatureFlagSystem.SharedKernel.Returns;

namespace UnoSquare.FeatureFlagSystem.SharedKernel.Messaging.Contracts;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}
