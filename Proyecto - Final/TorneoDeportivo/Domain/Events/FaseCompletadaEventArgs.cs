namespace TorneoDeportivo.Domain.Events;

public sealed class FaseCompletadaEventArgs : EventArgs
{
    public int                   TotalPartidosDefinidos { get; }
    public IReadOnlyList<string> ResumenTabla           { get; }

    public FaseCompletadaEventArgs(int totalPartidosDefinidos, List<string> resumenTabla)
    {
        if (totalPartidosDefinidos < 0)
            throw new ArgumentOutOfRangeException(nameof(totalPartidosDefinidos));

        TotalPartidosDefinidos = totalPartidosDefinidos;
        ResumenTabla = (resumenTabla ?? throw new ArgumentNullException(nameof(resumenTabla)))
                       .AsReadOnly();
    }
}
