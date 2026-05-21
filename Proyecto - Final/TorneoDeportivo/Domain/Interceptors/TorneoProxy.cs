using TorneoDeportivo.Domain.Entities;
using TorneoDeportivo.Domain.Events;
using TorneoDeportivo.Domain.Interfaces;

namespace TorneoDeportivo.Domain.Interceptors;

public class TorneoProxy
{
    private readonly Torneo             _torneo;
    private readonly List<IInterceptor> _interceptores;

    public event EventHandler<PartidoFinalizadoEventArgs>? PartidoFinalizado
    {
        add    => _torneo.PartidoFinalizado += value;
        remove => _torneo.PartidoFinalizado -= value;
    }

    public event EventHandler<FaseCompletadaEventArgs>? FaseCompletada
    {
        add    => _torneo.FaseCompletada += value;
        remove => _torneo.FaseCompletada -= value;
    }

    public IReadOnlyList<Equipo>  Equipos  => _torneo.Equipos;
    public IReadOnlyList<Partido> Partidos => _torneo.Partidos;

    public TorneoProxy(ITorneoEngine engine, IEnumerable<IInterceptor> interceptores)
    {
        _torneo        = new Torneo(engine);
        _interceptores = interceptores?.ToList()
                         ?? throw new ArgumentNullException(nameof(interceptores));
    }

    public void InicializarTorneo(List<string> nombresEquipos)
    {
        var invocacion = new Invocation(
            methodName: "InicializarTorneo",
            arguments:  new object[] { nombresEquipos },
            accionReal: () => _torneo.InicializarTorneo(nombresEquipos)
        );

        EjecutarCadena(invocacion);
    }

    public void RegistrarMarcador(Guid partidoId, int gLocal, int gVis)
    {
        var invocacion = new Invocation(
            methodName: "RegistrarMarcador",
            arguments:  new object[] { partidoId, gLocal, gVis },
            accionReal: () => _torneo.RegistrarMarcador(partidoId, gLocal, gVis)
        );

        EjecutarCadena(invocacion);
    }

    private void EjecutarCadena(Invocation invocacion)
    {
        Action cadena = _interceptores
            .AsEnumerable()
            .Reverse()
            .Aggregate(
                seed: (Action)invocacion.Proceed,
                func: (siguiente, interceptor) =>
                {
                    var interceptorCapturado = interceptor;
                    var siguienteCapturado   = siguiente;

                    return () =>
                    {
                        invocacion.ReturnValue = null;
                        var invocacionLocal = new Invocation(
                            invocacion.MethodName,
                            invocacion.Arguments,
                            siguienteCapturado
                        );
                        interceptorCapturado.Intercept(invocacionLocal);
                    };
                }
            );

        cadena();
    }
}
