namespace TorneoDeportivo.Domain.Entities;

public class Equipo
{
    public Guid   Id          { get; }
    public string Nombre      { get; }
    public int    GolesFavor  { get; private set; }
    public int    GolesContra { get; private set; }
    public int    Puntos      { get; private set; }
    public bool   EsBye       { get; }

    public Equipo(string nombre, bool esBye = false)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del equipo no puede estar vacío.", nameof(nombre));

        Id     = Guid.NewGuid();
        Nombre = nombre;
        EsBye  = esBye;
    }

    public void RegistrarResultado(int golesFavor, int golesContra, int puntos)
    {
        if (golesFavor  < 0) throw new ArgumentOutOfRangeException(nameof(golesFavor));
        if (golesContra < 0) throw new ArgumentOutOfRangeException(nameof(golesContra));

        GolesFavor  += golesFavor;
        GolesContra += golesContra;
        Puntos      += puntos;
    }

    public void ResetearEstadisticas()
    {
        GolesFavor  = 0;
        GolesContra = 0;
        Puntos      = 0;
    }

    public override string ToString() => EsBye ? $"[BYE] {Nombre}" : Nombre;
}
