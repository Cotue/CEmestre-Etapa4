# Contrato KANE3-47 (E4-02) — Modelar dominio y API común

## 1. Propósito, alcance y estado real
Materializa el modelo de dominio inmutable y las interfaces compartidas para que las historias
E4-03 a E4-09 trabajen en paralelo. Estado: **implementado y probado** (70 pruebas MSTest verdes).
No incluye lectores, estrategias concretas, sesión, proyector, formatter ni GUI.

## 2. Archivos modificados y dependencias
| Archivo | Namespace |
|---|---|
| `src/CEmestre.Core/Domain/WeekDay.cs`, `ScheduleBlock.cs`, `CourseGroup.cs`, `Course.cs`, `CourseSelection.cs`, `RejectionKind.cs`, `RejectionReason.cs`, `Combination.cs`, `CombinationDataset.cs` | `CEmestre.Core.Domain` |
| `src/CEmestre.Core/Domain/DomainGuard.cs` (internal) | `CEmestre.Core.Domain` |
| `src/CEmestre.Core/IO/ICombinationSource.cs`, `DataLoadException.cs` | `CEmestre.Core.IO` |
| `src/CEmestre.Core/Ordering/IOrderingCriterion.cs`, `CombinationSorter.cs` | `CEmestre.Core.Ordering` |
| `src/CEmestre.Core/Presentation/WeeklyBlock.cs` | `CEmestre.Core.Presentation` |
| `src/CEmestre.Core/CEmestre.Core.csproj` (InternalsVisibleTo) | — |
| `tests/CEmestre.Core.Tests/{Domain,IO,Ordering,Presentation}/*Tests.cs` | `CEmestre.Core.Tests.*` |
| Eliminados: `CoreInfo.cs`, `SmokeTests.cs` (andamio de KANE3-46). `MainForm.cs` queda solo con título. | — |

Dependencias: Domain no referencia otros módulos. IO, Ordering y Presentation solo usan Domain y BCL.

## 3. API pública implementada
| Tipo | Firma |
|---|---|
| `enum WeekDay` | Monday=0, Tuesday, Wednesday, Thursday, Friday, Saturday |
| `ScheduleBlock` | `(WeekDay day, int startMinute, int endMinute)`; `Day`, `StartMinute`, `EndMinute`, `DurationMinutes`; `const MinutesPerDay = 1440` |
| `CourseGroup` | `(int number, IReadOnlyList<ScheduleBlock> blocks)`; `Number`, `Blocks` |
| `Course` | `(string code, string name, int credits, string career, string area, IReadOnlyList<CourseGroup> groups)` |
| `CourseSelection` | `(Course course, CourseGroup group)`; `Course`, `Group`, `Credits`/`Career`/`Area` derivados |
| `enum RejectionKind` | CareerBalance, AreaLimit, Incompatibility |
| `RejectionReason` | constructor privado; `ForCareerBalance(career)`, `ForAreaLimit(area)`, `ForIncompatibility(courseA, courseB)`; `Kind`, `Career?`, `Area?`, `CourseA?`, `CourseB?` |
| `Combination` | `(int ordinal, IReadOnlyList<CourseSelection> selections, int totalCredits, bool isAccepted, RejectionReason? reason)` |
| `CombinationDataset` | `(IReadOnlyList<Combination> combinations)` |
| `ICombinationSource` | `CombinationDataset Load(string catalogPath, string evaluationPath)` |
| `DataLoadException : Exception` | `(string code, string filePath, string message, Exception? innerException = null)`; `Code`, `FilePath`; constantes `InputIo`, `JsonSyntax`, `Schema`, `Reference`, `Schedule` |
| `IOrderingCriterion` | `Id`, `Label`, `decimal? Score(Combination)` |
| `CombinationSorter` (static) | `IReadOnlyList<Combination> Sort(IReadOnlyList<Combination> source, IOrderingCriterion criterion)` |
| `WeeklyBlock` | `(WeekDay day, int startMinute, int endMinute, string courseCode, string courseName, int groupNumber)` |

Firmas documentadas para historias posteriores (no implementadas aquí): `ExplorerSession` (§12, E4-08A),
`WeeklyScheduleProjector.Project` (§13, E4-07A), `ReasonFormatter.Format` (§13, E4-08A),
`WeeklyScheduleControl.ShowSchedule` (§14.1, E4-07B).

```mermaid
classDiagram
 CombinationDataset "1" *-- "0..*" Combination
 Combination "1" *-- "0..*" CourseSelection
 Combination "1" *-- "0..1" RejectionReason
 CourseSelection --> Course
 CourseSelection --> CourseGroup
 Course "1" *-- "0..*" CourseGroup
 CourseGroup "1" *-- "0..*" ScheduleBlock
 ScheduleBlock --> WeekDay
 RejectionReason --> RejectionKind
 class IOrderingCriterion { <<interface>> +Id +Label +Score(Combination) decimal? }
 class ICombinationSource { <<interface>> +Load(catalogPath, evaluationPath) CombinationDataset }
 CombinationSorter ..> IOrderingCriterion
 CombinationSorter ..> Combination
 ICombinationSource ..> CombinationDataset
```

## 4. Algoritmos, reglas e invariantes
- Clases `public sealed`, propiedades get-only. Colecciones copiadas con `Array.AsReadOnly(source.ToArray())` tras rechazar lista o elementos null (`DomainGuard.CopyWithoutNulls`).
- `ScheduleBlock` y `WeeklyBlock`: día definido; `0 <= inicio < fin < 1440`; sin redondeo; madrugada y sábado permitidos.
- `Course`: textos no blancos y conservados sin trim ni cambio de caso; créditos `>= 0`; números de grupo únicos. `CourseGroup`: número positivo; bloques vacíos permitidos.
- `CourseSelection`: el grupo debe ser la misma instancia (`ReferenceEquals`) contenida en `Course.Groups` y tener al menos una sesión.
- `RejectionReason`: solo el payload del tipo es no nulo y no blanco.
- `Combination`: ordinal `> 0`, total `>= 0` sin recalcular, razón null si y solo si aceptada; vacía válida. `CombinationDataset`: vacío válido, ordinales únicos, duplicados de contenido conservados.
- `CombinationSorter`: calcula `Score` una vez por elemento; orden por (no vacía antes que vacía, número antes que null, score ascendente, ordinal ascendente); devuelve colección nueva de solo lectura; no muta la entrada; sin `switch` por criterio.

## 5. Errores y casos límite
Argumentos inválidos lanzan `ArgumentNullException`, `ArgumentException` o `ArgumentOutOfRangeException`.
`DataLoadException` solo se define aquí; su uso con datos reales corresponde a E4-03/04/05.
Casos cubiertos: cero créditos, horas 0 y 1439, 24:00 rechazado, intervalo invertido o igual, enum fuera de rango,
grupo ajeno con el mismo número, grupo seleccionado sin sesiones, nulls, copias defensivas, razón incoherente,
combinación y dataset vacíos, ordinal duplicado.

## 6. Pruebas
Comando: `dotnet test CEmestre.sln` (SDK 10.0.404, MSTest).
Resultado observado: **70 correctas, 0 con errores, 0 advertencias**.

| Clase de prueba | Cubre |
|---|---|
| `ScheduleBlockTests` | valores, duración, extremos, sábado/madrugada, intervalos y días inválidos |
| `CourseGroupTests`, `CourseTests` | números, textos, créditos, duplicados, nulls, copias defensivas |
| `CourseSelectionTests` | pertenencia real, grupo ajeno, grupo sin sesiones, metadatos derivados |
| `RejectionReasonTests` | tres tipos con payload exclusivo, datos en blanco |
| `CombinationTests`, `CombinationDatasetTests` | aceptada/rechazada, vacía, total sin recalcular, ordinales |
| `DataLoadExceptionTests`, `WeeklyBlockTests` | firmas, códigos, invariantes |
| `DomainGuardTests` | acceso a internals mediante InternalsVisibleTo |
| `CombinationSorterTests` | orden, empate, vacías al final, null, una llamada por elemento, no mutación, sustitución de criterios |

## 7. Criterios de aceptación
| # | Estado | Evidencia |
|---|---|---|
| 1 | Cumplido | 7 clases y 2 enums según §9; tests de dominio |
| 2 | Cumplido | `ICombinationSource`, `IOrderingCriterion`, `DataLoadException`, `WeeklyBlock`; firmas restantes referenciadas en §3 |
| 3 | Cumplido | `CombinationSorterTests` con `DelegateCriterion` de prueba |
| 4 | Cumplido | 70 pruebas; Domain sin dependencias; UML en §3 |
| 5 | Cumplido | no se implementaron lectores, estrategias, sesión, proyector, formatter ni GUI. **Pendiente:** revisión de API por rutas A/C |

## 8. Divergencias del maestro
- `DomainGuard` (internal): helper de copia defensiva para no repetir código; no es API pública.
- `DataLoadException` añade constantes para los cinco códigos de §10 y rechaza `code`/`filePath` en blanco.
- `ScheduleBlock.MinutesPerDay` pública como constante compartida con `WeeklyBlock`.
- `WeeklyBlock` repite la validación de intervalo en lugar de envolver un `ScheduleBlock`, para mantener sus propiedades planas según §13.

## 9. Limitaciones y siguientes pasos
- La suma de créditos no se valida en el dominio; corresponde al lector de Prolog (E4-04).
- Siguientes: E4-03 y E4-04 en paralelo, E4-06 (estrategias concretas sobre `CombinationSorter`) y E4-07B (control con `WeeklyBlock` sintético).
