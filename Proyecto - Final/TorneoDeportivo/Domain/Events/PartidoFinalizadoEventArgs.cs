using TorneoDeportivo.Domain.Entities;

namespace TorneoDeportivo.Domain.Events;

public sealed class PartidoFinalizadoEventArgs : EventArgs
{
    public Guid   PartidoId { get; }
    public Equipo Ganador   { get; }

    public PartidoFinalizadoEventArgs(Guid partidoId, Equipo ganador)
    {
        PartidoId = partidoId;
        Ganador   = ganador ?? throw new ArgumentNullException(nameof(ganador));
    }
}
