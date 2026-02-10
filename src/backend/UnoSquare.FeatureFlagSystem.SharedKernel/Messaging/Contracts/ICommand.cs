using MediatR;
using UnoSquare.FeatureFlagSystem.SharedKernel.Returns;

namespace UnoSquare.FeatureFlagSystem.SharedKernel.Messaging.Contracts;

public interface ICommand : IRequest<Result>, IBaseCommand
{
}

public interface ICommand<TReponse> : IRequest<Result<TReponse>>, IBaseCommand
{
}

public interface IBaseCommand
{
}
