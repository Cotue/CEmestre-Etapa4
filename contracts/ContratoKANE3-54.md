# Contrato KANE3-54 (E4-09) — Integrar flujo de la GUI

## 1. Propósito, alcance y estado real

**HU:** Como estudiante, quiero abrir ambos archivos, explorar las combinaciones y ver su horario en una sola aplicación para usar el resultado completo.

Referencia normativa: `ContratoArquitecturaEtapa4.md` consolidado v1.1, §§14, 14.2, 15 y E4-09; contratos KANE3-47 a KANE3-53. E4-09 depende de E4-05, 06, 07 y 08.

KANE3-53 adelantó la composición de producción, el diseño de MainForm y la interacción básica. KANE3-54 completa los estados de carga y error, la distinción de todas rechazadas, la medición de rendimiento y la evidencia de integración, sin duplicar la implementación heredada.

**Estado:** implementación y auditoría estática terminadas; compilación Debug sin advertencias observada en la salida compartida; regresión de 240/240 y pruebas manuales satisfactorias confirmadas por el integrante. Ningún tiempo de carga reportado superó 80 ms. No se aportaron mediciones individuales, capturas finales, salida explícita del build/test Release ni resultados individualizados M01–M15. La evidencia de Release debe conservarse antes de declarar cerrado formalmente el CA5. Commit, publicación de cambios y revisión final del diff pendientes de confirmación.

Rama de trabajo `feature/KANE3-54`, creada desde `feature/KANE3-53` según la decisión del integrante. La presencia de los contratos 45–53 y el código integrado fue observada en la salida de inspección del repositorio. No se dispone del hash de base ni de la confirmación explícita de upstream en esta conversación. No se realiza merge a `main` en esta historia.

## 2. Archivos modificados y dependencias

| Archivo | Cambio |
|---|---|
| `src/CEmestre.Desktop/MainForm.cs` | Modificado: estados, protección durante carga, errores y medición. |
| `tests/CEmestre.Core.Tests/Integration/GuiFlowTests.cs` | Nuevo: cuatro métodos, diez casos de integración Core. |
| `tests/fixtures/synthetic/gui_vacio.json` | Nuevo: dataset vacío. |
| `tests/fixtures/synthetic/gui_combinacion_vacia.json` | Nuevo: una combinación aceptada sin selecciones. |
| `tests/fixtures/synthetic/gui_todas_rechazadas.json` | Nuevo: tres combinaciones rechazadas, una por tipo de razón. |
| `tests/fixtures/synthetic/gui_referencia_incompatible.json` | Nuevo: primera combinación válida estructuralmente, referencia inexistente en la segunda. |
| `tests/fixtures/synthetic/gui_json_invalido.txt` | Nuevo: JSON deliberadamente truncado; conservar extensión `.txt`. |
| `tests/manual/KANE3-54/PruebasGUI.md` | Nuevo: procedimiento reproducible M01–M15, oráculo y tabla de tiempos. |
| `contracts/ContratoKANE3-54.md` | Este contrato. |

Se conservan sin cambios `Program.cs`, `MainForm.Designer.cs`, recursos del formulario, `ExplorerSession`, `ReasonFormatter`, lectores, Adapter, estrategias, dominio, `WeeklyScheduleProjector`, `WeeklyScheduleControl` y proyectos. No se incorporan paquetes ni contenedor DI. Los fixtures se copian al directorio de pruebas mediante la configuración heredada de KANE3-48.

Dependencias: Desktop → Core.Application, Core.IO, Core.Domain, Core.Ordering y Core.Presentation; WinForms, BCL (`System.Diagnostics.Stopwatch`, `System.Text.StringBuilder`). Core no depende de Desktop. Las pruebas de integración referencian Core, no WinForms.

## 3. API y composición implementada

No cambia ninguna firma pública. El constructor sin argumentos continúa siendo compatible con el Designer; no abre archivos ni registra los eventos de producción. El constructor parametrizado valida dependencias, criterios no vacíos, elementos no nulos, identificadores únicos y presencia del criterio activo; registra eventos una sola vez.

```csharp
public partial class MainForm : Form
{
    public MainForm();
    public MainForm(ICombinationSource source, ExplorerSession session,
                    IReadOnlyList<IOrderingCriterion> criteria);
}
```

Las firmas anteriores describen la API, no constituyen una clase compilable independiente. Program conserva la composición de KANE3-53:

```csharp
ICombinationSource source = new JsonFilesCombinationAdapter();
IReadOnlyList<IOrderingCriterion> criteria =
[
    new FewerDaysCriterion(),
    new FewerGapsCriterion(),
    new EarlierAverageStartCriterion(),
    new ShorterLongestDayCriterion()
];
var session = new ExplorerSession(criteria[0]);
using var form = new MainForm(source, session, criteria);
System.Windows.Forms.Application.Run(form);
```

Se mantiene `[STAThread]` y `ApplicationConfiguration.Initialize()` antes de componer los objetos. Menos días es el criterio inicial. No hay lógica de JSON, fórmulas de estrategias ni evaluación académica en MainForm.

```mermaid
flowchart TD
    P[Program] --> A[JsonFilesCombinationAdapter]
    P --> C[Cuatro estrategias]
    P --> S[ExplorerSession]
    P --> F[MainForm]
    F -->|ICombinationSource.Load| A
    F -->|Replace / Clear / ChangeCriterion / Select| S
    S -->|CombinationSorter| C
    A --> D[CombinationDataset]
    D --> S
    S -->|SelectedCombination| F
    F --> R[ReasonFormatter]
    F --> W[WeeklyScheduleProjector]
    W -->|IReadOnlyList de WeeklyBlock| U[WeeklyScheduleControl]
    F --> U
```

### Métodos privados relevantes de MainForm

| Método | Responsabilidad |
|---|---|
| `RegisterEvents()` / `BindCriteria()` | Eventos y selector de estrategias. |
| `BrowseJsonFile(TextBox target, string title)` | Abrir diálogo; cambiar ruta solo si se confirma. |
| `OnInputPathChanged(object? sender, EventArgs e)` | Marcar entradas pendientes sin sustituir dataset. |
| `LoadCombinations()` | Validar rutas, cargar, reemplazar o limpiar sesión y medir. |
| `OnCriterionChanged(object? sender, EventArgs e)` | Delegar ordenamiento a la sesión y refrescar. |
| `OnCombinationSelectionChanged(object? sender, EventArgs e)` | Seleccionar por ordinal y refrescar detalle. |
| `RefreshView()` | Reconstruir tabla, recuperar selección por ordinal, actualizar detalle y estado. |
| `RefreshSelectionDetails()` / `FormatDetails(Combination combination)` | Detalle de selección y proyección exacta. |
| `UpdateStatusBar()` | Resolver mensaje según estado. |
| `SetLoadingState(bool loading)` | Guardia, interacción, cursor y repintado inicial. |
| `LoadTimeText()` | Formatear tiempo de carga cuando existe. |

`SetControlsEnabled` de KANE3-53 se reemplaza por `SetLoadingState`. Los nuevos campos privados son `_isLoading` (`bool`) y `_lastLoadMilliseconds` (`double?`).

## 4. Algoritmo, estados e invariantes

### Carga

1. Si no hay dependencias de producción o ya hay una carga, retornar. Leer rutas desde los TextBox, aplicando `Trim` a las rutas, nunca a los metadatos de los cursos.
2. Reiniciar medición previa. Si falta una ruta, limpiar sesión, marcar error, refrescar vista y mostrar aviso; no invocar Adapter.
3. Activar `_isLoading`, deshabilitar `rootLayout`, establecer `UseWaitCursor`, actualizar estado y ejecutar `statusStrip.Refresh()` para mostrar «Cargando...» antes del trabajo síncrono.
4. Iniciar `Stopwatch`, llamar `_source.Load(catalogPath, evaluationPath)`, ejecutar `_session.Replace(dataset)`, borrar pendientes/error, refrescar tabla, detalle y horario. Guardar `Elapsed.TotalMilliseconds` después de `RefreshView`.
5. Ante `DataLoadException`, ejecutar `_session.Clear()`, eliminar pendientes y mostrar código, mensaje y ruta. Refrescar toda la vista. No convertir un fallo técnico en rechazo académico.
6. En `finally`, detener cronómetro y desactivar estado de carga, rehabilitando el contenedor. Mostrar el diálogo de error después de salir de ese estado.

```csharp
private void SetLoadingState(bool loading)
{
    _isLoading = loading;
    rootLayout.Enabled = !loading;
    UseWaitCursor = loading;
    UpdateStatusBar();
    if (loading)
        statusStrip.Refresh();
}
```

No se utiliza `Application.DoEvents`, tareas en segundo plano ni reentrada deliberada. Las guardias `_isLoading` y `_suppressUiEvents` impiden cambios de sesión durante carga/refresco. `_suppressUiEvents` se restaura mediante `finally` en binding y reconstrucción de filas.

### Estados de presentación

| Estado | Mensaje / comportamiento |
|---|---|
| Sin datos | «Sin datos cargados.»; dataset nulo, sin selección. |
| Entradas pendientes | «Entradas pendientes de cargar.»; conserva dataset anterior hasta intentar cargar. |
| Cargando | «Cargando...»; contenedor principal deshabilitado, cursor de espera. |
| Carga disponible | «Cargado: N combinaciones, M válidas.»; incluye tiempo de última carga exitosa. |
| Dataset vacío | «Dataset vacío (0 combinaciones).»; sin filas, detalle ni bloques, con tiempo. |
| Combinación vacía | Fila existente y seleccionada; detalle «Combinación sin cursos», proyección vacía. |
| Todas rechazadas | «Cargado: N combinaciones, 0 válidas. Todas rechazadas.»; todas las filas seleccionables. |
| Error | Mensaje contextual, sesión y vista limpias, controles nuevamente habilitados. |

Prioridad de barra: carga → error → entradas pendientes → sin dataset → dataset vacío → disponible/todas rechazadas. Combinación vacía se distingue en detalle, no en un estado global separado. Cancelar Examinar conserva texto de rutas y sesión; escoger la misma ruta tampoco marca cambio.

### Identidad, razones y horario

- La tabla conserva todas las combinaciones, incluidas rechazadas y duplicadas; cada fila guarda `Combination.Ordinal` en `Tag`. No ordena mediante encabezados.
- El cambio de criterio usa `ExplorerSession.ChangeCriterion`; se conserva la misma combinación por ordinal, no por índice de fila. La sesión trabaja desde el dataset original.
- Seleccionar una fila llama `Select(ordinal)`, sin ordenar nuevamente. `RefreshSelectionDetails` construye texto con ordinal, estado, créditos, razón y cursos, y entrega `WeeklyScheduleProjector.Project(selected)` a `WeeklyScheduleControl.ShowSchedule`.
- Sin selección, el detalle se vacía y se entrega `Array.Empty<WeeklyBlock>()`. No se modifica el control semanal ni se recalculan choques o veredictos.
- `ReasonFormatter` conserva los tres tipos de razón establecidos en KANE3-53. El total y el estado son los del dominio adaptado desde Prolog.

## 5. Errores y casos límite

| Caso | Manejo |
|---|---|
| Rutas incompletas | Error de entrada de GUI, sin código E4 inventado; limpia sesión y permite reintentar. |
| Archivo inexistente/inaccesible | `E4_INPUT_IO` propagado desde lector/Adapter. |
| JSON truncado | `E4_JSON_SYNTAX`. |
| Versión o estructura incorrecta | `E4_SCHEMA`. |
| Referencia ausente/ambigua o metadatos incompatibles | `E4_REFERENCE`. |
| Horario inválido/grupo seleccionado sin bloques | `E4_SCHEDULE`. |

`DataLoadException` se captura en la frontera GUI y muestra `Error [Code]: Message (Archivo: FilePath)`. Un error esperado de datos no devuelve un dataset parcial ni conserva el horario previo. La lógica de clasificación permanece en IO.

No se introduce una captura indiscriminada de `Exception`: fallos inesperados de programación o recursos no se presentan como errores de datos. El `finally` rehabilita el contenedor ante una excepción durante el bloque protegido; la recuperación ante excepciones inesperadas no está certificada por esta historia.

## 6. Pruebas y evidencia

### 6.1. Automáticas

| Método en GuiFlowTests | Casos | Verificación |
|---|---:|---|
| `LoadExploreReorderAndProjectEveryCombination` | 3 | Carga sintética, IC e IE; conserva cardinalidad, identidad y orden original del dataset; recorre cuatro criterios y todas las selecciones; proyección y razones. |
| `SyntheticFixtureHasExactKnownScheduleAndRejectionTexts` | 1 | Ordinal 2: CE1101 grupo 1, MAR/JUE 450–560; tres textos de rechazo; ordinal 5 sin bloques. |
| `EmptyAndRejectedDatasetsRemainDistinct` | 3 | Sin dataset frente a dataset vacío, combinación vacía y todas rechazadas. |
| `FailureThenClearAndRetryUsesFreshDataset` | 3 | JSON truncado, referencia incompatible y archivo inexistente; error, limpieza explícita, recarga y criterio conservado. |
| **Total** | **10** | Integración Core. |

| Par de fixtures de integración | Total | Aceptadas | Rechazadas |
|---|---:|---:|---:|
| `salida.json` + `evaluacion_prolog_fixture_provisional.json` | 5 | 2 | 3 |
| `salida.json` + `evaluacion_ic.json` | 48 | 28 | 20 |
| `salida_ie.json` + `evaluacion_ie.json` | 248 | 162 | 86 |

La prueba de errores simula explícitamente `Clear` del cliente. No ejecuta MainForm ni sus eventos. Los tests Core no sustituyen las pruebas manuales WinForms.

**Evidencia de ejecución aportada:**

- `dotnet build CEmestre.sln`: compilación Debug correcta en 2.2 s, sin errores ni advertencias en la salida compartida.
- Primera ejecución filtrada de `GuiFlowTests`: 9 aprobadas, 1 fallida, 0 omitidas; duración de pruebas 0.7 s. El test de JSON inválido esperaba `E4_JSON_SYNTAX` y recibió `E4_INPUT_IO`.
- Causa confirmada por el integrante: cambió la extensión del fixture de `.txt` a `.json` mientras la prueba buscaba `.txt`. Se restauró el nombre original `gui_json_invalido.txt`; no se modificó la expectativa ni los lectores.
- Resultado posterior reportado: **240/240 correctas**, correspondientes a 230 anteriores y 10 nuevas; ningún fallo restante reportado. No se adjuntó la salida de la ejecución final ni se identificó expresamente su configuración.

Comandos de reproducción y evidencia de Release por conservar:

```powershell
dotnet build CEmestre.sln
dotnet test CEmestre.sln --no-build --filter "FullyQualifiedName~GuiFlowTests"
dotnet build CEmestre.sln -c Release
dotnet test CEmestre.sln -c Release --no-build
```

### 6.2. Manuales

Procedimiento versionable: `tests/manual/KANE3-54/PruebasGUI.md`, M01–M15. Ejecutar la aplicación de producción, sin sustituir Program:

```powershell
dotnet run --project src/CEmestre.Desktop/CEmestre.Desktop.csproj -c Release --no-build
```

El integrante confirmó globalmente que las pruebas manuales funcionan («Todo perfecto»). Se registra esa confirmación, sin inventar observaciones o capturas por ID. Los escenarios solicitados fueron:

| Escenario | Resultado esperado según fixtures/procedimiento |
|---|---|
| Sintético compatible | 5 filas, 2 válidas; selección, detalle, razones y cambios de criterio. |
| `gui_vacio.json` | 0 filas y bloques, estado dataset vacío. |
| `gui_combinacion_vacia.json` | 1 fila válida sin cursos ni sesiones. |
| `gui_todas_rechazadas.json` | 3 filas, 0 válidas, razones y horarios. |
| `gui_json_invalido.txt` | E4_JSON_SYNTAX y limpieza. |
| `gui_referencia_incompatible.json` | E4_REFERENCE: CE1101 grupo 2147483647 en la segunda combinación; ninguna fila parcial. |
| Recarga IC | 48 filas, 28 válidas; recuperación tras error. |
| Cancelar, entradas pendientes, cambiar criterio y fila | Conservación de sesión/identidad y horario correspondiente. |

La guía manual añade apertura del Designer, rutas incompletas/inexistentes, IE y comprobación del estado de carga con breakpoint. No hay evidencia separada de cada uno de esos pasos o de los valores de depurador. El contrato KANE3-53 ya registra carga manual IC e IE en la implementación previa.

### 6.3. Medición y decisión de rendimiento

El integrante reportó: «ninguna prueba supero los 80ms de timepos de carga». Por tanto, el límite superior observado reportado es **80 ms**; no significa que 80 ms haya sido el máximo exacto. No se suministraron las nueve mediciones individuales previstas, ni condiciones detalladas, ni confirmación separada de cada repetición. No se calculan promedio, mediana ni percentiles ficticios.

`Stopwatch` mide desde después de `SetLoadingState(true)` hasta después de `RefreshView()` en una carga exitosa: lectura, unión, ordenamiento, reconstrucción de tabla, detalle y controles del horario seleccionado. No incluye el arranque, los diálogos, la rehabilitación final, el pintado posterior de Windows ni el consumo de memoria. No presenta tiempos de cargas fallidas. El formato de salida es `F1` con cultura actual.

**Decisión:** mantener carga síncrona para los datos probados. No hay evidencia que justifique asincronía, cancelación concurrente o paginación. Los 80 ms son evidencia reportada, no un umbral contractual universal. E4-11 debe medir cargas representativas de la corrida completa, tamaños y memoria antes de optimizar.

## 7. Criterios de aceptación

| CA | Resultado | Evidencia y alcance |
|---|---|---|
| 1 | Conforme estáticamente | Program heredado, constructor Designer sin IO, constructor de producción y dependencias por interfaz; sin DI container ni reglas académicas en GUI. |
| 2 | Implementado; confirmación manual global | Diálogos, cancelación, pendientes, guardias, contenedor deshabilitado y reintento. |
| 3 | Conforme; regresión aprobada y confirmación manual global | Identidad por ordinal, cuatro criterios, todas las filas, razones y proyección; GuiFlowTests. |
| 4 | Conforme; regresión aprobada y confirmación manual global | Estados explícitos, fixtures de vacíos/rechazo/error, limpieza y recarga. |
| 5 | Integración y medición reportadas; evidencia Release por conservar | 240/240, procedimiento M01–M15, tiempos no superiores a 80 ms reportados; build/test Release previstos, sin salida explícita adjunta. |

La funcionalidad está verificada según los resultados reportados; no se certifica una nueva ejecución independiente por el autor de este documento ni una corrida completa de los productores.

## 8. Precisiones, decisiones y divergencias del maestro

- E4-09 fue adelantada en KANE3-53; KANE3-54 realiza cambios incrementales solo sobre MainForm y añade evidencia. Se conserva la arquitectura, el Designer y la composición existente. Coordinar la propiedad de MainForm con el responsable de 08B.
- Se mantiene `LoadCombinations` en lugar del nombre orientativo `LoadData` del maestro: método privado, sin cambio de contrato público.
- Se decide limpiar los datos anteriores al pulsar Cargar con rutas incompletas, pero no al editar una ruta sin cargar. Es una precisión de la política de fallo, no una regla académica.
- Se deshabilita el contenedor principal en lugar de mantener una lista manual de controles individuales; la barra de estado queda disponible. Se fuerza su actualización antes de la operación síncrona sin `DoEvents`.
- Se muestra explícitamente «Todas rechazadas» y se agrega el tiempo de carga al estado exitoso. No se cambia el significado de aceptada/rechazada.
- Se agregan cinco fixtures sintéticos negativos/de frontera. El archivo truncado utiliza `.txt` deliberadamente; su contenido inválido es el objeto de la prueba. Debe mantenerse el nombre exacto esperado.
- La estrategia de rama se mantiene desde KANE3-53, sin merge inmediato a main. No se reescribe historial ni se modifican contratos previos para justificar el cierre.

## 9. Limitaciones, publicación y siguientes pasos

- Falta conservar salida explícita de `dotnet build/test -c Release`, hash de base, diff final y referencia del commit publicado. Las mediciones individuales y evidencias manuales por escenario pueden añadirse a `PruebasGUI.md` si están disponibles; no reconstruirlas de memoria como datos exactos.
- La GUI sigue siendo síncrona. Los archivos grandes podrían bloquearla; evaluar con datos representativos en E4-11. No se ha medido memoria en KANE3-54.
- Los tests Core no prueban controles WinForms ni la percepción visual de «Cargando...». Los fallos inesperados fuera de DataLoadException no tienen política de recuperación añadida. No se cambió el comportamiento de layout/escala de KANE3-52.
- Se trabajó con fixtures existentes; la compatibilidad con la exportación real de una misma corrida C → Racket → Prolog → C# no se declara certificada. E4-11 debe ejecutar productores, comparar cardinalidad, veredictos, razones y horarios, medir rendimiento/memoria y publicar `win-x64` self-contained según maestro.
- E4-10 (Observer) está excluida para el equipo de tres integrantes, según maestro. No introducir ese patrón para esta historia.

Antes de publicar: confirmar rama, conservar build y regresión Release, revisar los nueve archivos previstos y `git diff --cached --check`. Usar commit `KANE3-54: Completar integracion GUI y pruebas de flujo` y push a la rama 54; no merge a main sin acuerdo.
