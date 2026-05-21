using TorneoDeportivo.Domain.Entities;
using TorneoDeportivo.Domain.Interfaces;
using TorneoDeportivo.Domain.ValueObjects;

namespace TorneoDeportivo.Application;

public class TorneoEliminacion : ITorneoEngine
{
    private const int UmbralPartidosPlotter = 20;

    public string TipoTorneo => "Eliminación Directa";

    public List<Partido> GenerarFixture(List<Equipo> equipos)
    {
        if (equipos is null || equipos.Count < 2)
            throw new ArgumentException("Se necesitan al menos 2 equipos para generar el fixture.", nameof(equipos));

        int cantidadByes = CalcularByes(equipos.Count);

        var equiposBye = Enumerable
            .Range(1, cantidadByes)
            .Select(_ => new Equipo("BYE - Descansa", esBye: true))
            .ToList();

        var listaCompleta = equipos.Concat(equiposBye).ToList();

        var partidos = Enumerable
            .Range(0, listaCompleta.Count / 2)
            .Select(i => new Partido(listaCompleta[i * 2], listaCompleta[i * 2 + 1]))
            .ToList();

        return partidos;
    }

    public RecomendacionImpresion EvaluarEntornoImpresion(List<Partido> partidos)
    {
        if (partidos is null) throw new ArgumentNullException(nameof(partidos));

        return partidos.Count > UmbralPartidosPlotter
            ? new RecomendacionImpresion(
                TamanoHoja:       "Tabloide / Póster",
                Orientacion:      "Horizontal",
                MensajeLogistico: $"El torneo tiene {partidos.Count} partidos en la primera ronda. " +
                                  "Se recomienda imprimir el bracket en un Plotter de papelería " +
                                  "en formato tabloide horizontal para mejor visualización.")
            : new RecomendacionImpresion(
                TamanoHoja:       "Carta",
                Orientacion:      "Vertical",
                MensajeLogistico: $"El torneo tiene {partidos.Count} partidos. " +
                                  "Una impresión estándar en hoja carta es suficiente.");
    }

    private static int CalcularByes(int n)
    {
        int potencia = Enumerable
            .Range(0, 32)
            .Select(exp => (int)Math.Pow(2, exp))
            .First(p => p >= n);

        return potencia - n;
    }
}
