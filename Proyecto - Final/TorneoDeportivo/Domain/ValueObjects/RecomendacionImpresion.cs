namespace TorneoDeportivo.Domain.ValueObjects;

public record RecomendacionImpresion(
    string TamanoHoja,
    string Orientacion,
    string MensajeLogistico
);
