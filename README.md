# CEmestre — Etapa 4 (C#)

Explorador de horarios evaluados por Prolog. Integra catálogo de C y resultados de Prolog (generados a partir de Racket), permite explorar combinaciones aceptadas y rechazadas, ordenar por cuatro criterios y visualizar el horario semanal. No vuelve a generar combinaciones, evaluar reglas académicas ni detectar choques.

**Estado inicial:** planificación v1.0 consolidada y entorno comprobado en un proyecto temporal en un equipo. Este repositorio contiene la línea base documental, no una aplicación ya implementada. E4-01 (solución y pruebas en el repositorio real) y el desarrollo funcional están pendientes. El exportador definitivo de Prolog sigue en desarrollo paralelo. La prueba gráfica se realiza en E4-07.

## Por dónde comenzar

1. [Enunciado oficial](docs/referencias/CESEMESTRE%20Etapa%204.pdf).
2. [Contrato maestro v1.0](contracts/ContratoArquitecturaEtapa4.md).
3. [Backlog Scrum v1.0](docs/BacklogScrumEtapa4.md): historias, criterios, archivos y dependencias.
4. [Auditoría de diseño](docs/RevisionArquitecturaEtapa4.md): correcciones y pendientes.
5. [AGENTS.md](AGENTS.md): protocolo de trabajo para asistentes de código y equipo.
6. [Referencias de integración](docs/referencias/README.md) y [datos de prueba](tests/fixtures/README.md).

## Entorno

- Windows x64; SDK .NET 10 LTS 10.0.404 o parche posterior compatible de 10.0.4xx, según `global.json`.
- Visual Studio Community 2026 Insiders con desarrollo de escritorio .NET para el diseñador WinForms (validado localmente); un IDE estable compatible también puede utilizarse tras verificación. No usar APIs preliminares.
- VS Code con extensión `ms-dotnettools.csharp`; Git; MSTest; System.Text.Json.
- Ejecutar `dotnet --version` desde la raíz. El SDK 11 no debe seleccionarse para este proyecto.

## Estructura prevista (E4-01 y siguientes)

```text
CEmestre.sln
src/CEmestre.Core/       # Domain, IO, Ordering, Application, Presentation
src/CEmestre.Desktop/    # Program, MainForm, Controls
tests/CEmestre.Core.Tests/ # MSTest
contracts/              # maestro, plantilla y contratos individuales
docs/                   # backlog, auditoría, referencias y atributos
data/                   # archivos de ejecución (ver data/README.md)
tests/fixtures/         # datos de prueba controlados
```

Desktop y Tests dependen de Core; Core es independiente. Los directorios de código ya forman parte de la estructura inicial; la solución y los proyectos se crearán en E4-01. No hay stubs funcionales en este paquete.

Comandos objetivo, **una vez creada y verificada la solución en E4-01**:

```powershell
dotnet --version
dotnet restore CEmestre.sln
dotnet build CEmestre.sln -c Release
dotnet test CEmestre.sln -c Release
dotnet run --project src/CEmestre.Desktop/CEmestre.Desktop.csproj
dotnet publish src/CEmestre.Desktop/CEmestre.Desktop.csproj -c Release -r win-x64 --self-contained true -o artifacts/publish/win-x64
```

La publicación se distribuye con toda su carpeta. Comandos y evidencia reales de la aplicación definitiva se incorporarán a medida que se validen.

## Trabajo en equipo

Revisar dependencias en el backlog antes de iniciar una historia. IDs E4 son referencias de planificación hasta que el equipo cree tickets reales. Rama de integración, nombres de ramas y responsables nominales se acuerdan en E4-01. No mezclar a main sin autorización del equipo. Commits significativos de todos, revisión cruzada, pruebas específicas y regresión. Contratos individuales en `contracts/` siguiendo la plantilla. No versionar bin/obj/.vs/publicación, datos sensibles ni corridas no autorizadas. Mantener evidencias DI/AC desde el inicio; documentos PDF separados para el 2 de diciembre de 2026 a las 08:00, último commit ese día.

## Etapa 4 (C# / WinForms)

### Requisitos
- .NET SDK 10.0.404 (fijado por `global.json`)
- Visual Studio Community 2026 con la carga de trabajo "Desarrollo de escritorio de .NET"

### Estructura
- `src/CEmestre.Core`: lógica (dominio, lectores, adaptador, estrategias). No depende de WinForms.
- `src/CEmestre.Desktop`: interfaz WinForms. Depende de Core.
- `tests/CEmestre.Core.Tests`: pruebas MSTest de Core.

### Comandos
```powershell
dotnet restore CEmestre.sln
dotnet build CEmestre.sln
dotnet test CEmestre.sln
dotnet run --project src/CEmestre.Desktop/CEmestre.Desktop.csproj
```
