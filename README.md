# CEmestre — Etapa 4 (C#)

Explorador de escritorio (Windows Forms) de las combinaciones de horario evaluadas por Prolog. Une el catálogo
procesado por C con la evaluación de Prolog (que a su vez evaluó las combinaciones generadas por Racket), muestra
**todas** las combinaciones, válidas y rechazadas con su razón, permite **ordenarlas con cuatro criterios
intercambiables** y dibuja el **horario semanal** de la combinación seleccionada con código, nombre completo y grupo.

La etapa 4 es un explorador, no un motor académico: no genera combinaciones, no aplica políticas ni requisitos y no
detecta choques. Esas decisiones ya las tomaron C, Racket y Prolog.

Referencia de diseño: [`contracts/ContratoArquitecturaEtapa4.md`](contracts/ContratoArquitecturaEtapa4.md) (maestro).
Lo realmente implementado y probado por historia está en `contracts/ContratoKANE3-XX.md`.

## Requisitos

- Windows x64.
- .NET SDK **10.0.404** (o parche 10.0.4xx), fijado por `global.json`. Si también hay SDK 11 instalado, `global.json`
  hace que se use el 10. Comprobar con `dotnet --version` desde la raíz.
- Visual Studio Community 2026 con la carga "Desarrollo de escritorio de .NET" (para el diseñador WinForms), o VS Code
  con la extensión `ms-dotnettools.csharp`. La línea de comandos funciona sin IDE.
- Dependencias: solo BCL, `System.Text.Json` y MSTest 4.0.2 (pruebas). Sin paquetes adicionales.
- Solo para repetir corridas reales (no para usar la app): los repos de C, Racket y Prolog con `mingw32-make`/`gcc`,
  `racket` y `swipl` en el `PATH`.

## Estructura

```text
CEmestre.sln
global.json
src/
  CEmestre.Core/                 lógica, sin WinForms
    Domain/                      WeekDay, ScheduleBlock, CourseGroup, Course, CourseSelection,
                                 RejectionKind, RejectionReason, Combination, CombinationDataset
    IO/                          ICombinationSource, JsonFilesCombinationAdapter, CatalogJsonReader,
                                 EvaluationJsonReader, DataLoadException, Models/
    Ordering/                    IOrderingCriterion, CombinationSorter y 4 criterios
    Application/                 ExplorerSession
    Presentation/                WeeklyBlock, WeeklyScheduleProjector, ReasonFormatter
  CEmestre.Desktop/              Program, MainForm, Controls/WeeklyScheduleControl
tests/
  CEmestre.Core.Tests/           MSTest: Domain, IO, Ordering, Application, Presentation, Integration
  fixtures/real/                 catálogos y evaluaciones reales (IC e IE)
  fixtures/synthetic/            casos sintéticos (veredictos ficticios) y casos de error de la GUI
  fixtures/runs/<corrida>/       corridas reales completas de E4-11 con procedencia (bytes exactos, -text)
  manual/                        procedimientos de prueba manual de la GUI
scripts/                         corridas C → Racket → Prolog y verificación de publicación (E4-11)
evidencias/KANE3-55/             log de la verificación en clon limpio y mediciones
contracts/                       maestro y contratos individuales
```

Dependencias: `Desktop → Core` y `Tests → Core`. Core no conoce a Desktop ni a Tests. Dentro de Core, Domain no
depende de nadie; IO, Ordering y Presentation dependen solo de Domain; Application depende de Domain y Ordering.

## Compilar, probar y ejecutar

Desde la raíz del repositorio:

```powershell
dotnet --version                       # 10.0.4xx
dotnet restore CEmestre.sln
dotnet build CEmestre.sln -c Release
dotnet test CEmestre.sln -c Release
dotnet run --project src/CEmestre.Desktop/CEmestre.Desktop.csproj -c Release
```

## Publicación (entrega ejecutable)

```powershell
dotnet publish src/CEmestre.Desktop/CEmestre.Desktop.csproj -c Release -r win-x64 --self-contained true -o artifacts/publish/win-x64
& .\artifacts\publish\win-x64\CEmestre.Desktop.exe
```

La publicación es *self-contained*: no requiere tener .NET instalado, pero se distribuye **la carpeta completa**, no
solo el `.exe`. `scripts/Verificar-Publicacion.ps1` hace todo el proceso desde un clon limpio (solo entra lo que está
en commits), copia la carpeta fuera del repositorio, la comprime y la ejecuta, registrando comandos y exit codes en
`verificacion.log`:

```powershell
powershell -ExecutionPolicy Bypass -File scripts\Verificar-Publicacion.ps1 -Rama main
# en otro equipo, clonando desde GitHub:
powershell -ExecutionPolicy Bypass -File scripts\Verificar-Publicacion.ps1 -Origen https://github.com/Cotue/CEmestre-Etapa4.git -Rama main
```

## Uso de la aplicación

1. **Examinar** el catálogo de C (`catalogo.json` / `salida.json`, esquema 3.0) y la evaluación de Prolog
   (`evaluacion.json`, esquema 1.0) de **la misma corrida**.
2. **Cargar**. La lista muestra ordinal, créditos, estado y razón de cada combinación; la barra de estado indica
   cuántas hay, cuántas son válidas y el tiempo de carga.
3. Elegir el **criterio de ordenamiento** (por defecto «Menos días»). La selección se conserva al cambiar de criterio.
4. Seleccionar una fila: el panel de detalle muestra cada curso con código, nombre y grupo, y el horario semanal
   dibuja sus sesiones, también para combinaciones rechazadas.

Estados distinguidos: sin datos, entradas pendientes de cargar, cargando, dataset vacío, combinación sin cursos,
todas rechazadas y error. Si una carga falla, la vista se limpia (no se muestran datos parciales ni anteriores) y se
indica el código de error y el archivo.

## Integración con las etapas anteriores

```mermaid
flowchart LR
  TSV[TSV + historial] --> C[C: catálogo 3.0]
  C --> R[Racket: generar y filtrar]
  P0[Preferencias] --> R
  R --> P[Prolog: evaluar política]
  POL[politica.pl] --> P
  P --> A[C#: Adapter]
  C --> A
  A --> D[Dataset de dominio]
  D --> S[Strategy + ExplorerSession]
  S --> U[Windows Forms]
```

Cada etapa es un programa independiente que lee y escribe archivos; **C# no lanza las etapas anteriores**. C es la
autoridad de nombres y horarios; Prolog es la autoridad del veredicto, la razón, las selecciones y el total de
créditos. Ambos archivos deben venir de la **misma corrida**.

### Comandos de cada productor

| Etapa | Repositorio | Comando |
|---|---|---|
| C | `Paradogmas` | `mingw32-make clean; mingw32-make; .\cemestre.exe <tsv> <historial.txt> <salida.json> <IC\|IE>` |
| Racket | `ParadogmasRKT` | `racket src/main.rkt <catalogo.json> <preferencias.json> <salida.json>` |
| Prolog | `ParadogmasPL` | `swipl -q -s src/main.pl -- <combinaciones.json> <politica.pl> <salida.json>` |

El 4.º argumento de C (`IC` o `IE`) es el plan; el README del repo de C todavía no lo menciona.

### Repetir una corrida con procedencia

`scripts/corridas-e4-11.ps1` ejecuta C → Racket → Prolog con esos comandos mediante `scripts/Invoke-Corrida.ps1`,
que registra por paso el comando, el commit del productor (y si tenía cambios sin commit), la salida de consola, el
exit code, la duración y el SHA-256 de entradas y salidas en `procedencia.json`. Exige exit code 0 y que cada salida
se haya regenerado en ese paso. Las rutas de los tres repositorios están al inicio del script.

```powershell
# Sin parámetros: las dos corridas de evidencia (IC e IE), guardadas también como fixtures
powershell -ExecutionPolicy Bypass -File scripts\corridas-e4-11.ps1

# Corrida a la medida (por ejemplo en la defensa), sin guardarla como fixture
powershell -ExecutionPolicy Bypass -File scripts\corridas-e4-11.ps1 -Etiqueta otra-politica -Plan IC `
    -Tsv data/clean/compu_V3.tsv -Preferencias tests/fixtures/preferences/preferencias_ic.json `
    -Historial C:\ruta\otro_historial.txt -Politica C:\ruta\politica_50.pl

# Verificar las corridas guardadas
dotnet test CEmestre.sln -c Release --filter "FullyQualifiedName~RealRunTests"
```

| Parámetro | Valor por defecto | Relativo a |
|---|---|---|
| `-Plan` | `IC` | — (`IC` o `IE`) |
| `-Tsv` | IC: `data/clean/compu_V3.tsv`; IE: `data/clean/electro_V3.tsv` | repo de C |
| `-Preferencias` | `tests/fixtures/preferences/preferencias_ic.json` / `preferencias_ie.json` | repo de Racket |
| `-Historial` | `data/historiales/historial.txt` | repo de C |
| `-Politica` | `data/policy/politica.pl` | repo de Prolog |
| `-Fixture` | no | guarda la corrida a la medida en `tests/fixtures/runs/` |

Cada corrida queda en `data/runs/<corrida>/` (no versionado): `catalogo.json`, `combinaciones.json`,
`evaluacion.json`, `entradas/`, `corrida.log` y `procedencia.json`. En la app se abren `catalogo.json` y
`evaluacion.json` de esa carpeta. `RealRunTests` compara cada corrida guardada contra sus JSON originales
(procedencia, cardinalidad, razones, selecciones, nombres y bloques) y escribe `mediciones-e4-11.md` en la carpeta
de salida de las pruebas. Los fixtures de `tests/fixtures/runs/` se guardan con `-text` en `.gitattributes` para que
Git no cambie los saltos de línea y los SHA-256 sigan coincidiendo.

## Resultados de la integración real (KANE3-55)

Corridas del 2 de diciembre de 2026 (historial `MA0101 FI1101 MA1102 FI1102 FI1201`, política
`data/policy/politica.pl`); los tres pasos de cada corrida terminaron con exit code 0.

| Corrida | Parámetros que cambian | Combinaciones | Aceptadas | Balance | Área | Incompat. |
|---|---|---:|---:|---:|---:|---:|
| `ic-20261202-1807` | IC, `compu_V3.tsv`, `preferencias_ic.json` | 48 | 28 | 16 | 1 | 3 |
| `ie-20261202-1807` | IE, `electro_V3.tsv`, `preferencias_ie.json` | 248 | 162 | 24 | 14 | 48 |

Carga medida en Release (mediana de 5, tras una de calentamiento): IC 16.1 ms, IE 24.9 ms; reordenar con los cuatro
criterios: 0.3 ms y 1.8 ms. Verificación en clon limpio: build Release sin advertencias, 242/242 pruebas, publicación
win-x64 de 273 archivos (117.4 MB) ejecutada fuera del repositorio. Detalle y procedimiento:
[`contracts/ContratoKANE3-55.md`](contracts/ContratoKANE3-55.md) y `evidencias/KANE3-55/`.

## Formatos de entrada

**Catálogo de C** (`schemaVersion` = `"3.0"`). Se leen `codigo`, `nombre`, `creditos` (entero ≥ 0), `carrera`,
`area`, `grupos[].numero` (entero > 0) y `grupos[].horarios[]` con `dia` (`LUN`…`SAB`), `inicio` y `fin` (`HH:mm`,
inicio < fin, sin 24:00). Los demás campos (`plan`, `requisitos`, `choques`, etc.) se ignoran. Los textos se conservan
exactos, sin recortar ni cambiar mayúsculas.

**Evaluación de Prolog** (`schemaVersion` = `"1.0"`). Cada elemento de `combinaciones` tiene `selecciones[]`
(`curso`, `grupo`, `creditos`, `carrera`, `area`), `creditosTotales`, `cumple` y `razon` (null explícito si cumple):

| `razon.codigo` | Dato | Texto mostrado |
|---|---|---|
| `BALANCE_CARRERA` | `carrera` | No cumple el balance de la carrera {carrera}. |
| `LIMITE_AREA` | `area` | No cumple el límite del área {area}. |
| `INCOMPATIBILIDAD` | `cursoA`, `cursoB` | Cursos incompatibles: {cursoA} y {cursoB}. |

Se conservan todas las combinaciones y su orden, incluso duplicadas. La suma de créditos de las selecciones debe
coincidir con `creditosTotales` (comprobación de integridad, no regla académica).

## Errores de carga

| Código | Causa |
|---|---|
| `E4_INPUT_IO` | archivo inexistente o no legible |
| `E4_JSON_SYNTAX` | JSON mal formado o truncado |
| `E4_SCHEMA` | versión, campo faltante, tipo incorrecto, razón desconocida o contradictoria, total incoherente |
| `E4_REFERENCE` | curso o grupo duplicado, selección que no existe en el catálogo o metadatos distintos |
| `E4_SCHEDULE` | día u hora inválidos, intervalo invertido, grupo seleccionado sin sesiones |

La carga es todo o nada: ante cualquier error no se devuelve un dataset parcial.

## Criterios de ordenamiento (Strategy)

Todas las estrategias implementan `IOrderingCriterion.Score(Combination)`; **menor es mejor**. Se calculan sobre las
sesiones de los grupos seleccionados y no usan el veredicto académico.

| Criterio | `Id` | Score |
|---|---|---|
| Menos días | `days` | cantidad de días distintos con clase |
| Menos huecos | `gaps` | suma de minutos libres entre sesiones del mismo día (por día: ordenar por inicio, sumar `max(0, inicio − finOcupado)` y actualizar `finOcupado = max(finOcupado, fin)`) |
| Inicio promedio más temprano | `average-start` | promedio decimal de la primera hora de cada día con clase (null si no hay sesiones) |
| Menor jornada máxima | `longest-day` | máximo, entre días, de (último fin − primer inicio) |

`CombinationSorter` ordena por: no vacías antes que vacías, score numérico antes que null, score ascendente y, en
empate, ordinal ascendente. Calcula el score una vez por combinación y no modifica la lista original. Agregar un
criterio nuevo no requiere tocar el sorter.

## Diseño orientado a objetos y patrones

- **Encapsulamiento:** clases `sealed` con propiedades de solo lectura; los constructores validan invariantes y hacen
  copias defensivas de las colecciones.
- **Adapter:** `ICombinationSource` (target) es lo que usa la GUI; `JsonFilesCombinationAdapter` adapta las dos
  representaciones externas (catálogo de C y evaluación de Prolog) al dominio, uniendo cada selección con su
  curso/grupo mediante un índice `(código, grupo)` y reutilizando las mismas instancias.
- **Strategy:** `IOrderingCriterion` con cuatro implementaciones intercambiables en tiempo de ejecución;
  `ExplorerSession` y `CombinationSorter` las usan sin `switch`.
- Observer no aplica: es requisito solo para equipos de cuatro integrantes (E4-10 excluida).

```mermaid
classDiagram
  class ICombinationSource { <<interface>> +Load(catalogPath, evaluationPath) CombinationDataset }
  ICombinationSource <|.. JsonFilesCombinationAdapter
  JsonFilesCombinationAdapter --> CatalogJsonReader
  JsonFilesCombinationAdapter --> EvaluationJsonReader
  class IOrderingCriterion { <<interface>> +Id +Label +Score(Combination) decimal? }
  IOrderingCriterion <|.. FewerDaysCriterion
  IOrderingCriterion <|.. FewerGapsCriterion
  IOrderingCriterion <|.. EarlierAverageStartCriterion
  IOrderingCriterion <|.. ShorterLongestDayCriterion
  ExplorerSession ..> CombinationSorter
  CombinationSorter ..> IOrderingCriterion
  MainForm --> ICombinationSource
  MainForm --> ExplorerSession
  MainForm --> WeeklyScheduleControl
```

## Pruebas

- Unitarias e integración de Core con MSTest: `dotnet test CEmestre.sln -c Release` (242 pruebas).
- `tests/fixtures/real/`: pares reales IC (`salida.json` + `evaluacion_ic.json`, 48 combinaciones) e IE
  (`salida_ie.json` + `evaluacion_ie.json`, 248 combinaciones).
- `tests/fixtures/synthetic/`: veredictos ficticios para casos límite; no representan política real.
- `tests/fixtures/runs/`: corridas reales de E4-11, verificadas por `RealRunTests` (procedencia, cardinalidad,
  metadatos, razones, bloques y mediciones). Si la carpeta no existe, esas pruebas quedan como inconclusas.
- GUI: procedimiento manual en `tests/manual/KANE3-54/PruebasGUI.md`.

## Limitaciones conocidas

- La carga es síncrona; con los datos reales medidos (mediana de 25 ms para 248 combinaciones) no se justificó
  asincronía.
- Las mediciones varían entre ejecuciones del mismo equipo; se registran los valores observados sin fijar umbrales.
  La memoria retenida se mide con `GC.GetTotalMemory` y es aproximada.
- Se aceptan solo los esquemas `3.0` (C) y `1.0` (Prolog). Un cambio de formato en un productor requiere actualizar
  los lectores, los fixtures y las pruebas.
- C# no verifica que el catálogo y la evaluación pertenezcan a la misma corrida más allá de que todas las referencias
  y metadatos coincidan; por eso las corridas se guardan juntas con su procedencia.
- `scripts/corridas-e4-11.ps1` tiene las rutas locales de los tres repositorios; en otro equipo hay que ajustarlas.
- No se probó en distintos DPI ni pantallas pequeñas más allá del equipo de desarrollo.

## Contratos

| Historia | Contenido |
|---|---|
| KANE3-45 (E4-00) | Contratos de frontera y fixtures |
| KANE3-46 (E4-01) | Infraestructura |
| KANE3-47 (E4-02) | Dominio y API común |
| KANE3-48 (E4-03) | Lector del catálogo de C |
| KANE3-49 (E4-04) | Lector de evaluaciones de Prolog |
| KANE3-50 (E4-05) | Adapter |
| KANE3-51 (E4-06) | Estrategias de ordenamiento |
| KANE3-52 (E4-07) | Horario semanal |
| KANE3-53 (E4-08) | Sesión, razones y GUI |
| KANE3-54 (E4-09) | Flujo integrado de la GUI |
| KANE3-55 (E4-11) | Integración real y publicación |

## Trabajo en equipo

Una rama por historia (`feature/KANE3-XX`), commits pequeños con el ID de la historia, revisión cruzada antes de
integrar y regresión completa antes de cada merge. No se fusiona a `main` sin acuerdo del equipo. No se versionan
`bin/`, `obj/`, `.vs/`, `*.user`, `TestResults/`, `artifacts/` ni `data/runs/`.
