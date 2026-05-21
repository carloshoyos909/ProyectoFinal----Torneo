namespace TorneoDeportivo.Domain.Interceptors;

public class Invocation : IInvocation
{
    private readonly Action _accionReal;

    public string   MethodName  { get; }
    public object[] Arguments   { get; }
    public object?  ReturnValue { get; set; }

    public Invocation(string methodName, object[] arguments, Action accionReal)
    {
        MethodName  = methodName  ?? throw new ArgumentNullException(nameof(methodName));
        Arguments   = arguments   ?? throw new ArgumentNullException(nameof(arguments));
        _accionReal = accionReal  ?? throw new ArgumentNullException(nameof(accionReal));
    }

    public void Proceed() => _accionReal();
}
