using TorneoDeportivo.Domain.Entities;
using TorneoDeportivo.Domain.Interfaces;
using TorneoDeportivo.Domain.ValueObjects;

namespace TorneoDeportivo.Application;

public class TorneoGrupos : ITorneoEngine
{
    private const int TamanoGrupo          = 4;
    private const int UmbralPartidosGrande = 30;

    public string TipoTorneo => "Fase de Grupos";

    public List<Partido> GenerarFixture(List<Equipo> equipos)
    {
        if (equipos is null || equipos.Count < 2)
            throw new ArgumentException("Se necesitan al menos 2 equipos.", nameof(equipos));

        var grupos = equipos
            .Select((equipo, indice) => new { equipo, indice })
            .GroupBy(x => x.indice / TamanoGrupo)
            .Select(g => g.Select(x => x.equipo).ToList())
            .ToList();

        var todosLosPartidos = grupos
            .SelectMany(grupo => CalcularRondasRoundRobin(grupo))
            .ToList();

        return todosLosPartidos;
    }

    public RecomendacionImpresion EvaluarEntornoImpresion(List<Partido> partidos)
    {
        if (partidos is null) throw new ArgumentNullException(nameof(partidos));

        return partidos.Count > UmbralPartidosGrande
            ? new RecomendacionImpresion(
                TamanoHoja:       "Tabloide / Póster",
                Orientacion:      "Horizontal",
                MensajeLogistico: $"La fase de grupos tiene {partidos.Count} partidos en total. " +
                                  "Se recomienda imprimir la tabla en un Plotter de papelería " +
                                  "en formato tabloide horizontal para mejor visualización.")
            : new RecomendacionImpresion(
                TamanoHoja:       "Carta",
                Orientacion:      "Vertical",
                MensajeLogistico: $"La fase de grupos tiene {partidos.Count} partidos. " +
                                  "Una impresión estándar en hoja carta es suficiente.");
    }

    private static List<Partido> CalcularRondasRoundRobin(List<Equipo> grupo)
    {
        var equipos = grupo.Count % 2 != 0
            ? grupo.Append(new Equipo("Descansa", esBye: true)).ToList()
            : grupo.ToList();

        int n        = equipos.Count;
        int rondas   = n - 1;
        var partidos = new List<Partido>();

        for (int ronda = 0; ronda < rondas; ronda++)
        {
            var partidosRonda = Enumerable
                .Range(0, n / 2)
                .Select(i => new Partido(equipos[i], equipos[n - 1 - i]))
                .ToList();

            partidos.AddRange(partidosRonda);

            var ultimo = equipos[n - 1];
            for (int i = n - 1; i > 1; i--)
                equipos[i] = equipos[i - 1];
            equipos[1] = ultimo;
        }

        return partidos;
    }
}
