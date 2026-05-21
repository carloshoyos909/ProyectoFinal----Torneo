namespace TorneoDeportivo.Domain.Interceptors;

public interface IInvocation
{
    string   MethodName  { get; }
    object[] Arguments   { get; }
    object?  ReturnValue { get; set; }

    void Proceed();
}
