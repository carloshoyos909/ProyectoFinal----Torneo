using TorneoDeportivo.Domain.Events;
using TorneoDeportivo.Domain.Interfaces;

namespace TorneoDeportivo.Domain.Entities;

public class Torneo
{
    private readonly ITorneoEngine _engine;
    private readonly List<Equipo>  _equipos  = new();
    private readonly List<Partido> _partidos = new();

    public IReadOnlyList<Equipo>  Equipos  => _equipos.AsReadOnly();
    public IReadOnlyList<Partido> Partidos => _partidos.AsReadOnly();

    public event EventHandler<PartidoFinalizadoEventArgs>? PartidoFinalizado;
    public event EventHandler<FaseCompletadaEventArgs>?    FaseCompletada;

    public Torneo(ITorneoEngine engine)
    {
        _engine = engine ?? throw new ArgumentNullException(nameof(engine));
    }

    public void InicializarTorneo(List<string> nombresEquipos)
    {
        if (nombresEquipos is null || nombresEquipos.Count < 2)
            throw new ArgumentException("Se necesitan al menos 2 equipos para inicializar el torneo.", nameof(nombresEquipos));

        _equipos.Clear();
        _partidos.Clear();

        var equiposCreados = nombresEquipos
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Select(n => new Equipo(n.Trim()))
            .ToList();

        _equipos.AddRange(equiposCreados);

        var fixture = _engine.GenerarFixture(_equipos.ToList());
        _partidos.AddRange(fixture);
    }

    public void RegistrarMarcador(Guid partidoId, int gLocal, int gVis)
    {
        var partido = _partidos.FirstOrDefault(p => p.Id == partidoId)
            ?? throw new InvalidOperationException($"No se encontró el partido con Id {partidoId}.");

        partido.RegistrarMarcador(gLocal, gVis);

        var ganador = partido.EvaluarGanador();
        if (ganador is not null)
            PartidoFinalizado?.Invoke(this, new PartidoFinalizadoEventArgs(partido.Id, ganador));

        bool faseCompleta = _partidos
            .Where(p => !p.Local.EsBye && !p.Visitante.EsBye)
            .All(p => p.Definido);

        if (faseCompleta)
        {
            var resumen = _partidos
                .Where(p => p.Definido)
                .Select(p =>
                {
                    var ganadorPartido = p.EvaluarGanador();
                    return new[] { p.Local.Nombre, p.Visitante.Nombre, ganadorPartido?.Nombre ?? "Empate" }
                        .Aggregate((acum, parte) => $"{acum} vs {parte}");
                })
                .ToList();

            int totalDefinidos = _partidos.Count(p => p.Definido);

            FaseCompletada?.Invoke(this, new FaseCompletadaEventArgs(totalDefinidos, resumen));
        }
    }
}
