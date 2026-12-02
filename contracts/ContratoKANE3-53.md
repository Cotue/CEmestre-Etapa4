# Contrato KANE3-53 (E4-08 + E4-09) — Explorar combinaciones, selección, razones y GUI integrada

## 1. Propósito, alcance y estado real
Implementa la sesión de exploración y el formato de razones (08A), la lista, selector y detalle en
`MainForm` (08B) y la composición final de la aplicación (E4-09, adelantada en esta historia por
compartir `MainForm` y `Program.cs`). Estado: **implementado y probado** (230 pruebas MSTest verdes
y prueba manual de la GUI con datos reales).

## 2. Archivos modificados y dependencias
| Archivo | Cambio |
|---|---|
| `src/CEmestre.Core/Application/ExplorerSession.cs` | Nuevo |
| `src/CEmestre.Core/Presentation/ReasonFormatter.cs` | Nuevo |
| `tests/CEmestre.Core.Tests/Application/ExplorerSessionTests.cs` | Nuevo |
| `tests/CEmestre.Core.Tests/Presentation/ReasonFormatterTests.cs` | Nuevo |
| `src/CEmestre.Desktop/MainForm.Designer.cs` | Diseño completo de la ventana |
| `src/CEmestre.Desktop/MainForm.cs` | Eventos, carga, selección y refresco |
| `src/CEmestre.Desktop/Program.cs` | Composición de producción; reemplaza el banco de pruebas temporal de KANE3-52 |

Dependencias: `Application` → Domain y Ordering. `Presentation` → Domain. Desktop → Core
(Adapter, sesión, estrategias, proyector, formatter y `WeeklyScheduleControl`). No se modificó
`WeeklyScheduleControl` ni otro código de Core.

## 3. API implementada
```csharp
public sealed class ExplorerSession
{
    public ExplorerSession(IOrderingCriterion initialCriterion);
    public CombinationDataset? Dataset { get; }
    public IOrderingCriterion CurrentCriterion { get; }
    public IReadOnlyList<Combination> OrderedCombinations { get; }
    public Combination? SelectedCombination { get; }
    public void Replace(CombinationDataset dataset);
    public void Clear();
    public void ChangeCriterion(IOrderingCriterion criterion);
    public void Select(int ordinal);
}

public static class ReasonFormatter
{
    public static string Format(RejectionReason reason);
}

public partial class MainForm : Form
{
    public MainForm();   // diseñador
    public MainForm(ICombinationSource source, ExplorerSession session,
                    IReadOnlyList<IOrderingCriterion> criteria);
}
```

## 4. Reglas e invariantes
**ExplorerSession**
- `Replace` ordena con el criterio actual y selecciona la primera del nuevo orden, o `null` si está vacío.
- `ChangeCriterion` reordena el dataset original y conserva la selección por ordinal; sin datos solo cambia el criterio.
- `Select` busca por ordinal sin reordenar; si no existe lanza `ArgumentException`.
- `Clear` deja dataset, lista y selección vacíos y conserva el criterio.
- Calcula el resultado antes de cambiar el estado. No conoce IO ni WinForms.

**ReasonFormatter**
| Tipo | Texto |
|---|---|
| CareerBalance | «No cumple el balance de la carrera {career}.» |
| AreaLimit | «No cumple el límite del área {area}.» |
| Incompatibility | «Cursos incompatibles: {courseA} y {courseB}.» |

**MainForm**
- El constructor valida no nulos, lista no vacía, IDs únicos y que el criterio de la sesión esté en la lista. Los eventos se registran una sola vez.
- Examinar abre `OpenFileDialog`; cancelar no cambia nada; cambiar una ruta marca «Entradas pendientes de cargar».
- Cargar deshabilita los controles, llama `ICombinationSource.Load` y `ExplorerSession.Replace`. Ante `DataLoadException` limpia la sesión y la vista y muestra el código y el mensaje.
- Selector con los cuatro criterios; «Menos días» por defecto.
- `DataGridView` de solo lectura (ordinal, créditos, estado, razón), sin ordenamiento por encabezado; cada fila guarda su ordinal y la selección se hace por ordinal, nunca por índice. Guardia `bool` con `try/finally` evita eventos recursivos al refrescar.
- Detalle: ordinal, estado, razón, créditos y cada curso con código, nombre y grupo; «Combinación sin cursos» si está vacía. El horario se dibuja con `WeeklyScheduleProjector.Project`, también para rechazadas.
- Barra de estado distingue: sin datos, entradas pendientes, cargado (N combinaciones, M válidas), dataset vacío y error.
- La GUI no lee JSON ni aplica reglas académicas.

**Program**
Crea `JsonFilesCombinationAdapter`, los cuatro criterios (`FewerDaysCriterion` primero), la
`ExplorerSession` y `MainForm`; usa `System.Windows.Forms.Application.Run` con nombre completo para no
chocar con el namespace `CEmestre.Core.Application`.

## 5. Errores y casos límite
- `ExplorerSession`: criterio o dataset `null` → `ArgumentNullException`; ordinal inexistente → `ArgumentException`.
- `ReasonFormatter.Format(null)` → `ArgumentNullException`.
- Carga fallida: no queda dataset parcial ni datos anteriores visibles.

## 6. Pruebas
**Automáticas.** `dotnet test CEmestre.sln` → **230 correctas, 0 con errores**.

| Prueba | Verifica |
|---|---|
| Estado inicial | criterio, dataset nulo, lista vacía, sin selección |
| Replace | ordena y selecciona la primera; dataset vacío deja selección nula |
| ChangeCriterion | reordena (días 2,1,3 → huecos 2,3,1), conserva el ordinal y no muta el dataset; sin datos solo cambia el criterio |
| Select | rechazada seleccionable; ordinal inexistente lanza |
| Recarga | resetea la selección a la primera del nuevo dataset |
| Clear | conserva el criterio |
| ReasonFormatter | tres textos exactos; `null` lanza |

**Manual** (`dotnet run --project src/CEmestre.Desktop/CEmestre.Desktop.csproj`), resultado observado:

| Prueba | Resultado |
|---|---|
| `salida.json` + `evaluacion_ic.json` | «Cargado: 48 combinaciones, 28 válidas» |
| Seleccionar fila | detalle y horario se actualizan |
| Seleccionar rechazada | muestra la razón y su horario |
| Cambiar criterio | la lista se reordena y se conserva la combinación seleccionada |
| `salida_ie.json` + `evaluacion_ie.json` | 248 combinaciones, 162 válidas |
| Catálogo en lugar de evaluación | error `E4_SCHEMA` y lista vacía |
| Cancelar Examinar | sin cambios |

## 7. Criterios de aceptación (E4-08)
| # | Estado | Evidencia |
|---|---|---|
| 1 | Cumplido | Operaciones de la sesión según §12; tests |
| 2 | Cumplido | Ordinal inválido lanza; aceptadas y rechazadas seleccionables; vacío y sin datos diferenciados; el dataset no muta |
| 3 | Cumplido | `ReasonFormatter` sin reglas inventadas; lista con ordinal, total, estado y razón; panel de detalle |
| 4 | Cumplido | Grid de solo lectura sin sort, selección por ordinal, guardia; selector con 4 criterios, «Menos días» por defecto; probado con datos reales |
| 5 | Cumplido | Unitarias de sesión y formatter; prueba visual de lista; no se editó `WeeklyScheduleControl` |

Criterios de E4-09 cubiertos: composición en `Program`, examinar/cargar/cancelar/reintentar,
conservación de combinaciones y razones, actualización de detalle y horario, estados diferenciados y
error contextual.

## 8. Divergencias del maestro
- E4-09 se implementó dentro de esta historia porque comparte `MainForm` y `Program.cs` (un solo propietario de esos archivos).
- `Program.cs` reemplaza el banco de pruebas temporal que KANE3-52 había dejado en main.

## 9. Limitaciones y siguientes pasos
- La carga es síncrona; no se midió necesidad de asincronía (los datos reales cargan sin bloqueo perceptible).
- Pendiente E4-11: corrida completa C → Racket → Prolog → C# y publicación `win-x64` self-contained.
