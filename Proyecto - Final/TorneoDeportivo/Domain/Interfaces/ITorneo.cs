using TorneoDeportivo.Domain.Entities;
using TorneoDeportivo.Domain.ValueObjects;

namespace TorneoDeportivo.Domain.Interfaces;

public interface ITorneo
{
    string TipoTorneo { get; }

    List<Partido> GenerarFixture(List<Equipo> equipos);

    RecomendacionImpresion EvaluarEntornoImpresion(List<Partido> partidos);
}
