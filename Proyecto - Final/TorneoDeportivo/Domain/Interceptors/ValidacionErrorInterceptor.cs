using TorneoDeportivo.Domain.Interfaces;

namespace TorneoDeportivo.Domain.Interceptors;

public class ValidacionErrorInterceptor : IInterceptor
{
    public void Intercept(IInvocation invocation)
    {
        if (!ValidarPrecondiciones(invocation))
            return;

        try
        {
            invocation.Proceed();
        }
        catch (InvalidOperationException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n  [ERROR DE NEGOCIO] {ex.Message}");
            Console.ResetColor();
        }
        catch (ArgumentException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n  [ERROR DE ARGUMENTO] {ex.Message}");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($"\n  [ERROR INESPERADO] {ex.GetType().Name}: {ex.Message}");
            Console.ResetColor();
        }
    }

    private static bool ValidarPrecondiciones(IInvocation invocation)
    {
        return invocation.MethodName switch
        {
            "RegistrarMarcador"  => ValidarRegistrarMarcador(invocation.Arguments),
            "InicializarTorneo"  => ValidarInicializarTorneo(invocation.Arguments),
            _                    => true
        };
    }

    private static bool ValidarRegistrarMarcador(object[] args)
    {
        if (args.Length < 3)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("  [VALIDACIÓN] RegistrarMarcador requiere 3 argumentos: partidoId, gLocal, gVis.");
            Console.ResetColor();
            return false;
        }

        if (args[1] is int gLocal && gLocal < 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("  [VALIDACIÓN] Los goles del equipo local no pueden ser negativos.");
            Console.ResetColor();
            return false;
        }

        if (args[2] is int gVis && gVis < 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("  [VALIDACIÓN] Los goles del equipo visitante no pueden ser negativos.");
            Console.ResetColor();
            return false;
        }

        return true;
    }

    private static bool ValidarInicializarTorneo(object[] args)
    {
        if (args.Length == 0 || args[0] is not List<string> nombres || nombres.Count < 2)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("  [VALIDACIÓN] Se necesitan al menos 2 equipos para inicializar el torneo.");
            Console.ResetColor();
            return false;
        }
        return true;
    }
}
