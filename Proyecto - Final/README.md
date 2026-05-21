# Sistema de Gestión de Torneos Deportivos

Aplicación de consola desarrollada en **C# .NET 8** que permite crear y gestionar torneos deportivos en dos modalidades: eliminación directa y fase de grupos. El sistema fue diseñado como proyecto académico para demostrar la aplicación simultánea de cuatro paradigmas de programación en un mismo sistema cohesivo.

---

## Descripción del Sistema

El usuario puede:

- Elegir el tipo de torneo (Eliminación Directa o Fase de Grupos)
- Ingresar los equipos participantes
- Recibir automáticamente el fixture generado
- Registrar los marcadores de cada partido
- Ver en tiempo real quién ganó cada partido y cuándo se completa la fase
- Recibir una recomendación de impresión según el volumen del torneo

---

## Estructura del Proyecto

```
TorneoDeportivo/
├── Program.cs                            ← Punto de entrada
│
├── Domain/
│   ├── Entities/
│   │   ├── Equipo.cs                     ← Entidad de dominio rico
│   │   ├── Partido.cs                    ← Entidad de dominio rico
│   │   └── Torneo.cs                     ← Controlador principal
│   ├── Interfaces/
│   │   ├── ITorneo.cs                    ← Contrato base
│   │   ├── ITorneoEngine.cs              ← Contrato del motor inyectable
│   │   └── IInterceptor.cs              ← Contrato del aspecto
│   ├── Interceptors/
│   │   ├── IInvocation.cs               ← Contexto de la llamada interceptada
│   │   ├── Invocation.cs                ← Implementación del contexto
│   │   ├── LoggingInterceptor.cs        ← Aspecto de trazabilidad
│   │   ├── ValidacionErrorInterceptor.cs← Aspecto de validación
│   │   └── TorneoProxy.cs               ← Tejedor de aspectos
│   ├── Events/
│   │   ├── PartidoFinalizadoEventArgs.cs
│   │   └── FaseCompletadaEventArgs.cs
│   └── ValueObjects/
│       └── RecomendacionImpresion.cs    ← Tipo inmutable (record)
│
└── Application/
    ├── TorneoEliminacion.cs             ← Motor de eliminación directa
    └── TorneoGrupos.cs                  ← Motor de fase de grupos
```

---

## Cómo Ejecutar

**Requisitos:** .NET 8 SDK instalado

```bash
# Desde la carpeta TorneoDeportivo/
dotnet run
```

El programa es completamente interactivo. Sigue las instrucciones en pantalla.

---

## Los Cuatro Paradigmas

### 1. Programación Orientada a Objetos (POO)

**Decisión de diseño:** aplicar Dominio Rico en lugar de modelos anémicos.

En lugar de tener clases que solo guardan datos y dejar la lógica en servicios externos, cada entidad es responsable de su propio comportamiento.

| Principio | Decisión tomada |
|---|---|
| Encapsulamiento | `GolesFavor`, `GolesContra` y `Puntos` en `Equipo` son `private set`. Solo se modifican a través de `RegistrarResultado()` |
| Abstracción | `ITorneo` e `ITorneoEngine` definen contratos. `Torneo` nunca conoce la implementación concreta del motor |
| Polimorfismo | `TorneoEliminacion` y `TorneoGrupos` implementan la misma interfaz con comportamientos completamente distintos |
| Dominio Rico | `Partido` resuelve automáticamente los partidos contra Bye en su constructor, evalúa su propio ganador y notifica su finalización |
| Inyección de Dependencias | `Torneo` recibe el motor por constructor. Se puede cambiar de Eliminación a Grupos sin tocar una sola línea de `Torneo.cs` |

**Por qué esta decisión:** un modelo anémico habría requerido servicios externos que conocieran los detalles internos de cada entidad, generando acoplamiento. Con dominio rico, cada clase es autosuficiente.

---

### 2. Programación Funcional

**Decisión de diseño:** usar funciones puras y transformaciones declarativas para la lógica de cálculo y construcción de datos.

| Elemento | Decisión tomada |
|---|---|
| Función pura | `CalcularByes(n)` no tiene efectos secundarios. Recibe un entero y devuelve un entero. Siempre el mismo resultado para la misma entrada |
| Inmutabilidad | `RecomendacionImpresion` es un `record`. Una vez creado no se puede modificar. Cada evaluación produce un objeto nuevo |
| Transformación con LINQ | `GenerarFixture` construye la lista de partidos con `Select` y `Concat` sin mutar la lista original de equipos |
| Composición funcional | La cadena de interceptores en `TorneoProxy` se construye con `Aggregate`, componiendo funciones de afuera hacia adentro |
| Evaluación declarativa | `Where`, `Select`, `All` y `Count` en `RegistrarMarcador` expresan la intención sin describir el cómo |

**Por qué esta decisión:** la lógica de cálculo (byes, rondas, resúmenes) no necesita estado. Expresarla como funciones puras la hace predecible, testeable y libre de efectos secundarios inesperados.

---

### 3. Programación Orientada a Eventos

**Decisión de diseño:** usar eventos del dominio para notificar cambios de estado sin acoplar al emisor con el receptor.

| Elemento | Decisión tomada |
|---|---|
| `PartidoFinalizado` | Se dispara dentro de `Torneo` cada vez que se registra un marcador con ganador claro. El emisor no sabe quién escucha |
| `FaseCompletada` | Se dispara automáticamente cuando LINQ detecta que todos los partidos reales están definidos. Nadie lo llama explícitamente |
| `EventArgs` personalizados | `PartidoFinalizadoEventArgs` lleva el `Guid` del partido y el objeto `Equipo` ganador. `FaseCompletadaEventArgs` lleva el total y el resumen como `IReadOnlyList<string>` |
| Reexposición en el Proxy | `TorneoProxy` reexpone los eventos de `Torneo` con `add/remove` para que los suscriptores externos no necesiten conocer la clase interna |

**Por qué esta decisión:** si `Torneo` llamara directamente a funciones de consola o de notificación, estaría acoplado a la capa de presentación. Con eventos, `Torneo` solo anuncia lo que ocurrió y cualquier capa puede reaccionar sin que el dominio lo sepa.

---

### 4. Programación Orientada a Aspectos (AOP)

**Decisión de diseño:** implementar un proxy manual con cadena de interceptores para separar comportamientos transversales sin modificar las clases del dominio.

| Elemento | Decisión tomada |
|---|---|
| `TorneoProxy` | Envuelve a `Torneo` completamente. El programa interactúa con el proxy, no con `Torneo` directamente |
| `LoggingInterceptor` | Registra el nombre del método, los argumentos y el tiempo de ejecución antes y después de cada llamada |
| `ValidacionErrorInterceptor` | Valida precondiciones (goles no negativos, argumentos válidos) y captura excepciones de forma amigable. Si la validación falla, bloquea la ejecución |
| Cadena de interceptores | Se construye con `Aggregate` de forma funcional. El orden importa: Validación → Logging → Método real |
| `Invocation` | Encapsula el contexto de cada llamada: nombre del método, argumentos y la acción real a ejecutar (`Proceed`) |

**Por qué esta decisión:** sin AOP, cada método de `Torneo` tendría que incluir código de logging y validación mezclado con la lógica de negocio. Eso viola el principio de responsabilidad única. Con el proxy, `Torneo.cs` nunca fue modificado para agregar estos comportamientos.

---

## Flujo de una Llamada Interceptada

```
Program.cs
  → TorneoProxy.RegistrarMarcador()
    → ValidacionErrorInterceptor    [valida argumentos]
      → LoggingInterceptor          [registra entrada]
        → Torneo.RegistrarMarcador() [lógica real]
          → Partido.RegistrarMarcador()
            → evento PartidoFinalizado ──► handler en Program.cs
          ← LINQ verifica si fase completa
            → evento FaseCompletada ────► handler en Program.cs
      ← LoggingInterceptor          [registra salida y tiempo]
    ← ValidacionErrorInterceptor    [captura errores si los hay]
  ← TorneoProxy
```

---

## Tecnologías

- **Lenguaje:** C# 12
- **Plataforma:** .NET 8
- **Tipo de aplicación:** Console App
- **Dependencias externas:** ninguna (solo la BCL de .NET)

---

## Autores

Proyecto Final — Paradigmas de Programación  
Semestre 8
