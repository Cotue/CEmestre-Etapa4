# Contrato KANE3-52 (E4-07) — Representar horario semanal

## 1. Propósito, alcance y estado real

Como estudiante, quiero ver las sesiones de la combinación seleccionada ubicadas en una semana para saber a qué curso y grupo asistiría.

- **07A (Core):** proyecta una combinación a una colección plana de `WeeklyBlock`, sin modificar el dominio ni su evaluación.
- **07B (Desktop):** representa los bloques en un `UserControl` WinForms con seis columnas, eje temporal adaptable, texto completo, desplazamiento y carriles para sesiones simultáneas.

Referencia normativa: `ContratoArquitecturaEtapa4.md` consolidado v1.1, §§13, 14.1, 14.2, E4-07 y 22.3; contratos KANE3-47 y KANE3-50 para dominio y prueba integrada, respectivamente.

**Estado:** 07A implementada y pruebas específicas/regresión confirmadas en verde por el integrante (sin resumen numérico final pegado). 07B implementada en los archivos entregados y auditada estáticamente; las pruebas gráficas básicas de panel, texto largo, scroll, resize, Designer y CLI fueron confirmadas por el integrante. El formulario dinámico de prueba se habilitó al sustituir el `Program.cs` temporal; aún faltan los resultados por escenario y la regresión posterior a 07B. No se declara Done hasta verificar ambas subtareas, revisar el diff, obtener evidencia de la prueba gráfica final y cumplir el proceso de integración acordado.

Rama solicitada: `feature/KANE3-52`, creada a partir de `origin/feature/KANE3-50` por decisión del integrante, no por dependencia formal. El hash de origen y la publicación de la rama 52 no se han aportado en la conversación. E4-07 depende formalmente solo de E4-02 (KANE3-47). El Adapter heredado se utiliza exclusivamente en el cliente de prueba para escenarios reales. No se modifica `MainForm`, ni se integra todavía este control con el selector de combinaciones.

## 2. Archivos modificados y dependencias

| Archivo | Responsabilidad |
|---|---|
| `src/CEmestre.Core/Presentation/WeeklyScheduleProjector.cs` | Nuevo, 34 líneas en el paquete auditado. Proyección y orden estable. |
| `tests/CEmestre.Core.Tests/Presentation/WeeklyScheduleProjectorTests.cs` | Nuevo, 153 líneas, 7 métodos, 9 casos previstos. |
| `src/CEmestre.Desktop/Controls/WeeklyScheduleControl.cs` | Nuevo, 266 líneas. Disposición, escala, carriles, ejes, texto y limpieza. |
| `src/CEmestre.Desktop/Controls/WeeklyScheduleControl.Designer.cs` | Generado inicialmente por Community; versión final entregada de 52 líneas, con dos paneles estáticos y Dispose. |
| `src/CEmestre.Desktop/Controls/WeeklyScheduleControl.resx` | Generado por Community; se conserva. No se ha inspeccionado el contenido final local. |
| `contracts/ContratoKANE3-52.md` | Este contrato. |
| `tests/manual/KANE3-52/Program.cs.txt` | Ubicación propuesta para versionar el formulario temporal reproducible; pendiente de copiar. No se compila como parte de la aplicación. |

`src/CEmestre.Desktop/Program.cs` se sustituye temporalmente para ejecutar el formulario de prueba y debe restaurarse antes del commit. El archivo no forma parte del cambio definitivo. No se requieren modificaciones al dominio, modelos de presentación, lectores, Adapter, ordenamiento, proyectos ni fixtures.

Dependencias: `CEmestre.Core.Presentation` → `CEmestre.Core.Domain`; `CEmestre.Desktop` → `CEmestre.Core` mediante la referencia existente. El control usa `WeeklyBlock`, el enum `WeekDay`, BCL, LINQ, WinForms y System.Drawing. No se agregan paquetes. MSTest 4.0.2 y .NET 10 ya forman parte del proyecto. El formulario de prueba sí consume `ICombinationSource`, `JsonFilesCombinationAdapter` y el proyector, sin trasladar esas dependencias al control.

## 3. API pública e interna implementada

```csharp
// CEmestre.Core.Presentation
public static class WeeklyScheduleProjector
{
    public static IReadOnlyList<WeeklyBlock> Project(Combination combination);
}

// CEmestre.Desktop.Controls
public partial class WeeklyScheduleControl : UserControl
{
    public WeeklyScheduleControl();
    public void ShowSchedule(IReadOnlyList<WeeklyBlock> blocks);
}
```

Las firmas anteriores son descriptivas de la API, no cuerpos de implementación. `WeeklyBlock` es el modelo inmutable existente de E4-02: `Day`, `StartMinute`, `EndMinute`, `CourseCode`, `CourseName`, `GroupNumber`. Los días son lunes=0 a sábado=5; los minutos válidos son 0..1439, con fin estrictamente mayor al inicio.

Métodos privados relevantes de 07B: `AssignLanes`, `GetLaneWidth`, `CreateBlockLabel`, `DrawAxes`, `AddGridLine`, `AddDynamic`, `ClearDynamicControls`, `MinuteToY`, `FormatMinute`, `BlockText`. El record privado `Placement(WeeklyBlock Block, int Lane, int InputIndex)` conserva el índice de entrada de cada ocurrencia, incluso cuando sus datos son idénticos.

Cliente futuro (no integrado aquí):

```csharp
IReadOnlyList<WeeklyBlock> blocks = WeeklyScheduleProjector.Project(combination);
weeklyScheduleControl.ShowSchedule(blocks);
```

```mermaid
classDiagram
    class WeeklyScheduleProjector {
        +Project(Combination) IReadOnlyList~WeeklyBlock~
    }
    class WeeklyBlock {
        +Day
        +StartMinute
        +EndMinute
        +CourseCode
        +CourseName
        +GroupNumber
    }
    class WeeklyScheduleControl {
        +WeeklyScheduleControl()
        +ShowSchedule(IReadOnlyList~WeeklyBlock~) void
    }
    WeeklyScheduleProjector ..> Combination : lee sesiones
    WeeklyScheduleProjector ..> WeeklyBlock : crea
    WeeklyScheduleControl ..> WeeklyBlock : representa
    UserControl <|-- WeeklyScheduleControl
    WeeklyScheduleControl *-- Panel : scrollPanel y scheduleCanvas
```

## 4. Algoritmos, reglas e invariantes

### 4.1. Proyección 07A

Se recorre cada `CourseSelection` de la combinación y cada `ScheduleBlock` de su grupo. Se construye un `WeeklyBlock` por sesión con los seis datos exactos. No se usa el número de grupo como clave global ni se eliminan duplicados.

```csharp
return Array.AsReadOnly(blocks
    .OrderBy(block => block.Day)
    .ThenBy(block => block.StartMinute)
    .ThenBy(block => block.EndMinute)
    .ToArray());
```

LINQ conserva el orden de origen en empates. La colección resultante es de solo lectura e independiente de otras llamadas. Vacío produce una colección vacía. No consulta `IsAccepted` ni `Reason`, no altera ordinales, créditos, veredictos ni sesiones del dominio. Complejidad temporal O(B log B) y espacio adicional O(B), para B sesiones.

### 4.2. Estructura y escala 07B

`scrollPanel` (Dock Fill, AutoScroll) contiene `scheduleCanvas` (tamaño variable, sin Dock Fill). Son los únicos paneles estáticos de la versión final. El Designer no contiene lógica de proyección ni reglas académicas. El Label experimental se elimina en la versión dinámica.

`ShowSchedule` toma una copia de la colección de entrada. El eje comienza en la hora entera inferior al mínimo inicio y termina en la hora entera superior al máximo fin; en vacío utiliza 07:00–18:00. La marca 24:00 puede ser un extremo visual del eje, no una sesión válida del dominio. Se conservan los minutos originales de todos los bloques.

- Constantes: eje lateral de 76 px, origen vertical de 48 px, carril mínimo de 240 px y margen lateral de 4 px.
- El ancho del carril aumenta si una palabra o código necesita más espacio. La escala entera común (px/min) comienza en 1 y aumenta según la altura necesaria para el texto medido de cada Label y su duración.
- `Y(t) = 48 + (t - baseMinute) * pixelsPerMinute`; altura `Y(fin) - Y(inicio)`. No hay altura mínima individual que falsee la duración. Se utilizan operaciones `checked` para dimensiones y coordenadas relevantes.
- Las marcas del eje usan el primer intervalo de 1, 5, 15, 30 o 60 minutos que alcance 36 px de separación; se mantiene la hora exacta de cada sesión.
- Las seis columnas mantienen el orden LUN–SAB, aunque un día no tenga clases. El ancho de cada día depende de su cantidad de carriles, con al menos uno. Resize modifica el área visible con scroll; no cambia por sí mismo la escala calculada.

Cada Label muestra código, nombre completo, `Grupo N` y rango horario, con ajuste de texto y sin elipsis ni mnemónicos. El color es secundario; Tooltip y AccessibleName/AccessibleDescription ofrecen apoyo, no sustituyen el texto dentro del bloque. La medición se hace con TextRenderer y GetPreferredSize; la legibilidad efectiva requiere prueba visual.

### 4.3. Superposición y limpieza

`AssignLanes` ordena establemente por día/inicio/fin, conserva el índice original y busca el primer carril cuyo fin sea menor o igual al inicio siguiente. Si no existe, agrega otro carril. Los intervalos adyacentes pueden reutilizar carril; los simultáneos, incluso idénticos, se muestran lateralmente. Este algoritmo solo organiza la presentación: no declara choques, rechazos ni modifica la combinación.

`ClearDynamicControls` elimina los tooltips, retira y dispone los controles dinámicos registrados y vacía la lista. Se conservan los paneles estáticos. Se restablece el scroll al origen, se recalcula el lienzo y se reconstruye el horario. Cada sesión conserva su objeto `WeeklyBlock` en `Tag` y un nombre `sessionBlockN` según el índice de entrada. Un horario vacío conserva los ejes y muestra `Sin sesiones para mostrar.`. El ToolTip se dispone al finalizar el control; los Labels temporales sin padre se disponen en finally.

Costo de disposición: ordenamiento O(B log B), búsqueda lineal de carril por sesión (peor caso O(B²) si todos los intervalos requieren carriles nuevos), más medición del texto y generación de los ejes. No se reclama rendimiento medido.

## 5. Errores y casos límite

| Caso | Tratamiento |
|---|---|
| `Project(null)` | `ArgumentNullException`. |
| `ShowSchedule(null)` | `ArgumentNullException`. |
| Colección con un bloque nulo | `ArgumentException` antes de limpiar el horario anterior. |
| Día, grupo, texto o minutos inválidos | Rechazados por los constructores del dominio/modelo existente, no reinterpretados aquí. |
| Combinación rechazada | Se proyecta y dibuja igual que una aceptada. |
| Duplicados o superposición | Se conservan todas las ocurrencias y se disponen lateralmente cuando corresponda. |
| Sesión corta, madrugada, sábado | Geometría basada en minutos reales y desplazamiento. |
| Dimensiones fuera del rango entero | Posible `OverflowException` en cálculos checked. No se promete recuperación transaccional ante fallos de renderizado. |

No se generan errores `DataLoadException` en el control ni se reinterpretan errores del Adapter. El formulario experimental captura excepciones para mostrar `FALLO` y el detalle, sin convertirlas en rechazos académicos.

## 6. Pruebas: casos, comandos, resultados y evidencia

### 6.1. Unitarias de 07A

| Caso | Cantidad prevista |
|---|---:|
| `ProjectsEverySessionAndOrdersByDayStartAndEnd` | 1 |
| `ExactTimeTiesPreserveSelectionOrderIncludingGroupsOfSameCourse` | 1 |
| `RepeatedSelectionsAndIdenticalSessionsAreNotRemoved` | 1 |
| `PreservesOverlappingSessionsRegardlessOfEvaluation` | 2 |
| `EmptyCombinationReturnsEmptyCollection` | 2 |
| `ProjectRejectsNullCombination` | 1 |
| `DoesNotMutateSourceAndReturnsReadOnlyIndependentResults` | 1 |
| Total | 9 |

```powershell
dotnet build CEmestre.sln
dotnet test CEmestre.sln --no-build --filter "FullyQualifiedName~WeeklyScheduleProjectorTests"
dotnet test CEmestre.sln --no-build
```

**Resultado comunicado:** «ambos verdes» para pruebas específicas y regresión de 07A. 9 casos específicos y 214 totales (205 heredados + 9) eran los conteos previstos; no se aportó el resumen numérico de esos comandos. SDK 10.0.404 documentado en la base anterior. Falta conservar la salida final posterior a 07B.

### 6.2. Prueba progresiva de 07B (§14.1)

| Pareja | Evidencia real disponible |
|---|---|
| Panel AutoScroll + Label | Se creó el control y se configuró la jerarquía. Compilación inicial correcta con 3 CS8618; corregidas posteriormente. Funcionamiento básico confirmado por el integrante. |
| Texto largo + scroll | Label CS1502 con código, nombre y grupo; confirmación general «todo funcionando» después de probar ambos desplazamientos. No se adjuntó captura del resultado visual. |
| Resize + Designer/CLI | Compilación limpia reportada (2.3 s en una fase anterior). Se recuperó la generación automática del Designer y se confirmó funcionamiento de la configuración estática después de copiar el código. No hay mediciones de resize ni captura final adjunta. |
| Generación dinámica + posiciones | Paquete 07B entregado. El integrante confirmó que el formulario correcto aparece al reemplazar Program.cs. No se aportó todavía el estado OK de cada escenario. |
| Madrugada/sábado + limpieza/reconstrucción | Implementación y comprobaciones reproducibles preparadas; resultados individuales todavía no informados. |

Incidencias reales durante el desarrollo:

1. Namespace `Controls` no encontrado: todavía no existía el UserControl; se creó desde Community.
2. Tres advertencias CS8618: los campos de los componentes eran no anulables y se asignaban en `InitializeComponent`. Se corrigieron con inicializadores `null!`; no se deshabilitó el análisis nullable del proyecto.
3. F5 intentó ejecutar una biblioteca de clases; se indicó seleccionar `CEmestre.Desktop` o usar `dotnet run --project`. La captura recibida mostraba el error de ejecución, no un defecto de renderizado.
4. La primera creación dejó `InitializeComponent` en el archivo principal. Separarlo manualmente provocó CS0102 por declaraciones duplicadas y pérdida de la vista del diseñador. Se abandonó esa separación, se recuperó el control y se verificó la plantilla con `WeeklyScheduleProbe`, que generó .cs, .Designer.cs y .resx. Se recreó el definitivo mediante la plantilla correcta; el Probe no debe quedar versionado.
5. CS0103 por `InitializeComponent` ausente: persistía porque no se habían guardado los cambios (`Ctrl+Shift+S`). Se recuperó la compilación y la generación automática.
6. Los botones de prueba dinámica no aparecían porque se ejecutaba el `Program.cs` anterior. El integrante confirmó la sustitución del archivo existente. Los botones son del cliente de prueba, no del UserControl.

### 6.3. Prueba manual reproducible con comprobaciones automáticas

Conservar el archivo entregado `KANE3-52_Program_prueba.cs.txt` como `tests/manual/KANE3-52/Program.cs.txt` para permitir que otro integrante repita la prueba sin integrar el formulario experimental a producción. La siguiente secuencia supone que el `Program.cs` de producción original está en HEAD y que no contiene otros cambios que deban conservarse; verificar primero con `git diff -- src/CEmestre.Desktop/Program.cs`.

```powershell
# Desde la raíz del repo, con el Designer y la aplicación cerrados.
Copy-Item tests/manual/KANE3-52/Program.cs.txt src/CEmestre.Desktop/Program.cs -Force
dotnet build CEmestre.sln
dotnet run --project src/CEmestre.Desktop/CEmestre.Desktop.csproj --no-build
```

El formulario `KANE3-52 - Pruebas 07B` abre automáticamente el caso Catálogo CE/CS. Ejecutar todos los botones, incluyendo alternancia entre escenarios y repetir después de una carga no vacía. Registrar el mensaje de estado `OK`/`FALLO`, sesiones, escala y controles anteriores dispuestos. El formulario verifica cantidad, seis encabezados, identidad de bloques por Tag, posición y altura, pertenencia a la columna, límites del lienzo, texto completo en la propiedad Text, ausencia de intersecciones de rectángulos y disposición de controles anteriores. Repetir verifica también cardinalidad de controles. Vacío comprueba mensaje y marcas 07:00/18:00. La lectura visual, el desplazamiento y el resize se comprueban manualmente; no se deducen de Text ni de una captura aislada.

| Botón | Resultado esperado (no observado todavía) |
|---|---|
| Catálogo CE/CS | 3/3 sesiones de 110 min, nombres completos; martes y jueves CE1101, lunes CS1502. |
| Extremos y solapamiento | 8/8 sesiones; incluye lunes 00:00–00:30, duplicados 10:00–10:45, adyacente 11:20–11:35 y sábado 23:00–23:59. No se ocultan. |
| Vacío | 0/0, sin sesiones residuales y eje 07:00–18:00. |
| Real aceptada | 5 sesiones de la primera combinación aceptada no vacía del fixture IC (ordinal 1). |
| Real rechazada | 7 sesiones de la primera combinación rechazada no vacía del fixture IC (ordinal 7). |
| Repetir | Mismas sesiones y cantidad de controles; los anteriores quedan dispuestos. |

Datos comprobados estáticamente en `salida.json` y `evaluacion_ic.json`: CE1101 grupo 1, `introducción a la programación`, MAR/JUE 07:30–09:20; CS1502 grupo 1, `introducción a la técnica ciencia y tecnología`, LUN 09:30–11:20. El caso Catálogo CE/CS reproduce estas sesiones como muestra, no afirma que constituyan una combinación de Prolog. Los otros dos casos reales se cargan por el Adapter y el proyector desde `tests/fixtures/real/` (el formulario localiza ambos archivos ascendiendo desde AppContext.BaseDirectory). Los conteos 5 y 7 se calcularon independientemente sobre esos JSON; no son resultados de ejecución WinForms.

Después de cerrar el formulario, restaurar únicamente el Program.cs temporal, comprobar el Designer y ejecutar build y regresión final:

```powershell
git diff -- src/CEmestre.Desktop/Program.cs
# Solo si el diff contiene exclusivamente el formulario temporal:
git restore -- src/CEmestre.Desktop/Program.cs
dotnet build CEmestre.sln
dotnet test CEmestre.sln --no-build
git status --short --untracked-files=all
```

**Registro final pendiente:** salida de build/test, mensajes de los seis escenarios, prueba visual de texto/scroll/resize y reapertura final del Designer. Adjuntar capturas reales de CE/CS y extremos si están disponibles. No confundir los diagramas conceptuales de la conversación con evidencia de ejecución. No se ha ejecutado .NET ni WinForms en el entorno del asistente; la auditoría de los paquetes es estática.

## 7. Criterios de aceptación

| CA | Estado | Evidencia / condición completado |
|---|---|---|
| 1. Proyección exacta, estable, vacíos y rechazadas | Verificado por confirmación | Código y 9 casos específicos preparados; integrante confirmó pruebas en verde. |
| 2. Control, columnas, escala, texto completo y scroll | Implementado; verificación final pendiente | Pruebas estáticas iniciales confirmadas; comprobar texto y geometría en versión dinámica. |
| 3. Pruebas progresivas y registro de fallos | Parcialmente verificado | Incidencias y primeras parejas registradas; faltan resultados de parejas 4 y 5. |
| 4. Reconstrucción y superposición sin pérdida ni falsa duración | Implementado; ejecución pendiente | Carriles, geometría exacta y Dispose auditados; falta evidencia de escenarios dinámicos. |
| 5. Unitarias, prueba manual con fixtures y contrato | Parcialmente verificado | 07A en verde, contrato y harness preparados; falta evidencia final de 07B. |

La historia se cierra cuando los resultados pendientes estén verificados y registrados, no únicamente al abrir el formulario.

## 8. Divergencias del maestro, justificación y decisiones

- No se modifica la API del maestro ni el modelo `WeeklyBlock`; no requiere una enmienda arquitectónica.
- Se eligió una rama encadenada desde KANE3-50, aunque la dependencia formal es E4-02. Los commits heredados entrarán en un futuro merge si todavía no están en el destino.
- La edición manual de los generados se usó excepcionalmente para recuperar y después entregar la configuración de paneles, tras verificar la generación correcta con Community. No se recomienda como práctica habitual (§14.2); preservar el Designer y resx generados, verificar su reapertura final y evitar duplicar declaraciones.
- Se eligió escala entera común adaptativa, carriles de 240 px como mínimo, desplazamiento en ambos ejes, texto horario adicional, Tooltip y reinicio de scroll por carga. Estas son decisiones locales de presentación, no reglas académicas.
- Se propone guardar el harness como texto bajo `tests/manual/` para reproducibilidad; no se agrega un proyecto ni se altera el entry point definitivo. Su ubicación es una decisión documental, no una exigencia del maestro.

## 9. Limitaciones, integración y siguientes pasos

- No se ha medido el rendimiento en grandes horarios ni en pantallas/DPI diferentes. Una sesión de un minuto o un nombre muy largo puede aumentar considerablemente las dimensiones y la cantidad de marcas; comprobar límites de WinForms y accesibilidad si el caso aparece en datos reales. No corregir con alturas individuales falsas.
- La comprobación automatizada del harness no garantiza por sí sola que el texto se lea completo en cada fuente, DPI o tamaño de ventana. Se requiere inspección visual.
- No se ha inspeccionado el diff local final, ni confirmado el resultado numérico de regresión, ni recibido una captura de la representación dinámica. No se certifica el estado local de `.resx` ni del archivo de inicio.
- La siguiente integración gráfica (E4-09) podrá invocar `Project` y `ShowSchedule` al cambiar la selección, incluido vacío, sin duplicar la proyección ni introducir lógica académica. MainForm permanece fuera del alcance.
- Antes del cierre: completar §6.3, actualizar evidencia y §7, conservar el harness, restaurar Program.cs, revisar que no haya Probe ni cambios ajenos, obtener revisión de otro integrante, registrar commit y publicar `feature/KANE3-52`. No fusionar a main automáticamente; seguir la rama de integración acordada con el equipo.
