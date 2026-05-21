using TorneoDeportivo.Domain.Interfaces;

namespace TorneoDeportivo.Domain.Interceptors;

public class LoggingInterceptor : IInterceptor
{
    public void Intercept(IInvocation invocation)
    {
        var inicio = DateTime.Now;

        var argsTexto = invocation.Arguments
            .Select(a => a?.ToString() ?? "null")
            .Aggregate((acum, arg) => $"{acum}, {arg}");

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"  [LOG] → {invocation.MethodName}({argsTexto})");
        Console.ResetColor();

        try
        {
            invocation.Proceed();

            var duracion = (DateTime.Now - inicio).TotalMilliseconds;
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  [LOG] ← {invocation.MethodName} completado en {duracion:F1}ms");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($"  [LOG] ✖ {invocation.MethodName} falló: {ex.Message}");
            Console.ResetColor();
            throw;
        }
    }
}
