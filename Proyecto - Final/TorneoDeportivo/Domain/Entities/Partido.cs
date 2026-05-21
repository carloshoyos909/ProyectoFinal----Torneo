using TorneoDeportivo.Domain.Events;

namespace TorneoDeportivo.Domain.Entities;

public class Partido
{
    public Guid   Id             { get; }
    public Equipo Local          { get; }
    public Equipo Visitante      { get; }
    public int?   GolesLocal     { get; private set; }
    public int?   GolesVisitante { get; private set; }
    public bool   Definido       { get; private set; }

    public event EventHandler<PartidoFinalizadoEventArgs>? PartidoFinalizado;

    public Partido(Equipo local, Equipo visitante)
    {
        Local     = local     ?? throw new ArgumentNullException(nameof(local));
        Visitante = visitante ?? throw new ArgumentNullException(nameof(visitante));

        if (local.Id == visitante.Id)
            throw new InvalidOperationException("Un equipo no puede jugar contra sí mismo.");

        Id = Guid.NewGuid();

        if (local.EsBye || visitante.EsBye)
            ResolverPartidoBye();
    }

    public void RegistrarMarcador(int golesLocal, int golesVisitante)
    {
        if (Definido)
            throw new InvalidOperationException("El partido ya está definido y no puede modificarse.");
        if (golesLocal     < 0) throw new ArgumentOutOfRangeException(nameof(golesLocal));
        if (golesVisitante < 0) throw new ArgumentOutOfRangeException(nameof(golesVisitante));

        GolesLocal     = golesLocal;
        GolesVisitante = golesVisitante;
        Definido       = true;

        NotificarFinalizacion();
    }

    public Equipo? EvaluarGanador()
    {
        if (!Definido)
            throw new InvalidOperationException("No se puede evaluar el ganador de un partido no definido.");

        if (Local.EsBye)     return Visitante;
        if (Visitante.EsBye) return Local;

        return GolesLocal > GolesVisitante ? Local
             : GolesVisitante > GolesLocal ? Visitante
             : null;
    }

    private void ResolverPartidoBye()
    {
        GolesLocal     = Local.EsBye     ? 0 : 1;
        GolesVisitante = Visitante.EsBye ? 0 : 1;
        Definido       = true;

        NotificarFinalizacion();
    }

    private void NotificarFinalizacion()
    {
        var ganador = EvaluarGanador();
        if (ganador is not null)
            PartidoFinalizado?.Invoke(this, new PartidoFinalizadoEventArgs(Id, ganador));
    }

    public override string ToString() =>
        Definido
            ? $"{Local.Nombre} {GolesLocal} - {GolesVisitante} {Visitante.Nombre}"
            : $"{Local.Nombre} vs {Visitante.Nombre} (pendiente)";
}
