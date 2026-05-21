using TorneoDeportivo.Domain.Interceptors;

namespace TorneoDeportivo.Domain.Interfaces;

public interface IInterceptor
{
    void Intercept(IInvocation invocation);
}
