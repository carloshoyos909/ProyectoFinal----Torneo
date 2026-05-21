using TorneoDeportivo.Application;
using TorneoDeportivo.Domain.Events;
using TorneoDeportivo.Domain.Interceptors;
using TorneoDeportivo.Domain.Interfaces;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("╔══════════════════════════════════════════════════╗");
Console.WriteLine("║   SISTEMA DE GESTIÓN DE TORNEOS DEPORTIVOS       ║");
Console.WriteLine("╚══════════════════════════════════════════════════╝");
Console.WriteLine();

Console.WriteLine("Seleccione el tipo de torneo:");
Console.WriteLine("  [1] Eliminación Directa");
Console.WriteLine("  [2] Fase de Grupos");
Console.Write("Opción: ");
var opcion = Console.ReadLine();

var engine = opcion == "2"
    ? (ITorneoEngine) new TorneoGrupos()
    : new TorneoEliminacion();

Console.WriteLine($"\n► Modo seleccionado: {engine.TipoTorneo}");
Console.WriteLine();

var interceptores = new List<IInterceptor>
{
    new ValidacionErrorInterceptor(),
    new LoggingInterceptor()
};

var torneo = new TorneoProxy(engine, interceptores);

torneo.PartidoFinalizado += (sender, e) =>
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"  ✔ PARTIDO FINALIZADO → Ganador: {e.Ganador.Nombre}");
    Console.ResetColor();
};

torneo.FaseCompletada += (sender, e) =>
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("╔══════════════════════════════════════════════════╗");
    Console.WriteLine("║              ¡FASE COMPLETADA!                   ║");
    Console.WriteLine($"║  Total partidos definidos: {e.TotalPartidosDefinidos,-22}║");
    Console.WriteLine("╠══════════════════════════════════════════════════╣");
    foreach (var linea in e.ResumenTabla)
    {
        var lineaTruncada = linea.Length > 48 ? linea[..48] : linea.PadRight(48);
        Console.WriteLine($"║  {lineaTruncada}║");
    }
    Console.WriteLine("╚══════════════════════════════════════════════════╝");
    Console.ResetColor();
};

Console.Write("¿Cuántos equipos participan? ");
if (!int.TryParse(Console.ReadLine(), out int cantidadEquipos) || cantidadEquipos < 2)
{
    Console.WriteLine("Número inválido. Se usarán 4 equipos de ejemplo.");
    cantidadEquipos = 4;
}

var nombresEquipos = new List<string>();
Console.WriteLine($"\nIngrese los nombres de los {cantidadEquipos} equipos:");
for (int i = 1; i <= cantidadEquipos; i++)
{
    Console.Write($"  Equipo {i}: ");
    var nombre = Console.ReadLine();
    nombresEquipos.Add(string.IsNullOrWhiteSpace(nombre) ? $"Equipo {i}" : nombre);
}

Console.WriteLine();
torneo.InicializarTorneo(nombresEquipos);

var recomendacion = engine.EvaluarEntornoImpresion(torneo.Partidos.ToList());
Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("┌─ RECOMENDACIÓN DE IMPRESIÓN ──────────────────────┐");
Console.WriteLine($"│  Tamaño hoja : {recomendacion.TamanoHoja,-35}│");
Console.WriteLine($"│  Orientación : {recomendacion.Orientacion,-35}│");
var msg = recomendacion.MensajeLogistico;
Console.WriteLine($"│  Mensaje     : {(msg.Length > 35 ? msg[..35] : msg.PadRight(35))}│");
Console.WriteLine("└───────────────────────────────────────────────────┘");
Console.ResetColor();

Console.WriteLine();
Console.WriteLine($"► Fixture generado ({torneo.Partidos.Count} partidos):");
Console.WriteLine("─────────────────────────────────────────────────────");

var partidosPendientes = torneo.Partidos.Where(p => !p.Definido).ToList();

int numero = 1;
foreach (var p in torneo.Partidos)
{
    var estado = p.Definido ? $"  [AUTO] {p}" : $"  [{numero++}] {p}";
    Console.WriteLine(estado);
}

if (partidosPendientes.Count == 0)
{
    Console.WriteLine("\n  Todos los partidos fueron resueltos automáticamente (Byes).");
}
else
{
    Console.WriteLine();
    Console.WriteLine("► Ingrese los marcadores de los partidos pendientes:");
    Console.WriteLine("─────────────────────────────────────────────────────");

    foreach (var partido in partidosPendientes)
    {
        Console.WriteLine($"\n  {partido}");
        int gl = LeerEntero($"    Goles {partido.Local.Nombre}: ");
        int gv = LeerEntero($"    Goles {partido.Visitante.Nombre}: ");
        torneo.RegistrarMarcador(partido.Id, gl, gv);
    }
}

Console.WriteLine();
Console.WriteLine("Presione cualquier tecla para salir...");
Console.ReadKey();

static int LeerEntero(string mensaje)
{
    while (true)
    {
        Console.Write(mensaje);
        if (int.TryParse(Console.ReadLine(), out int valor) && valor >= 0)
            return valor;
        Console.WriteLine("    Ingrese un número válido (0 o mayor).");
    }
}
