# Contrato KANE3-50 (E4-05) — Integrar catálogo y evaluaciones (Adapter)

## 1. Propósito, alcance y estado real

Como estudiante, quiero cargar los resultados y sus cursos/grupos para explorar los horarios completos sin perder la evaluación académica.

El Adapter transforma el catálogo C 3.0 y las evaluaciones Prolog 1.0 en `CombinationDataset`, reutilizando las instancias del catálogo y conservando los resultados originales. No implementa reglas académicas, generación, comprobación de choques, ordenamiento ni GUI.

**Estado:** implementación preparada y auditada estáticamente contra el maestro v1.1 (§10, E4-05) y los contratos KANE3-47, 48 y 49. Regresión de la base: 170/170 aprobadas en el equipo del integrante. La compilación y las pruebas del incremento KANE3-50 no han sido informadas todavía; 35 nuevas y 205 totales son cantidades previstas, no resultados observados. No se declara cerrada la historia.

Rama `feature/KANE3-50`, base `e9a7ff6dd5a01e49ffd498e4281e37c6b33179b7` (HEAD, main y origin/main coincidían antes de implementar). Dependencias directas E4-03/KANE3-48 y E4-04/KANE3-49; dominio/API común KANE3-47, infraestructura KANE3-46 y datos KANE3-45.

## 2. Archivos y dependencias

| Archivo | Cambio |
|---|---|
| `src/CEmestre.Core/IO/JsonFilesCombinationAdapter.cs` | Nuevo; 89 líneas en paquete auditado, namespace `CEmestre.Core.IO`. |
| `tests/CEmestre.Core.Tests/Integration/AdapterTests.cs` | Nuevo; 444 líneas, 14 métodos y 35 casos previstos, namespace `CEmestre.Core.Tests.Integration`. |
| `contracts/ContratoKANE3-50.md` | Este contrato. |

Se reutilizan `ICombinationSource`, `DataLoadException`, `CatalogJsonReader`, `EvaluationJsonReader`, `SelectionRow`, `EvaluationRow`, `Course`, `CourseGroup`, `CourseSelection`, `Combination`, `CombinationDataset` y `RejectionReason`. BCL y MSTest 4.0.2 ya disponibles. No se añade referencia de proyecto, dependencia externa ni cambio a los lectores, dominio, proyectos o fixtures. El Adapter no analiza JSON; las pruebas sí usan `System.Text.Json` como oráculo independiente.

## 3. API y patrón Adapter

- `public sealed class JsonFilesCombinationAdapter : ICombinationSource`, constructor público implícito sin parámetros.
- `public CombinationDataset Load(string catalogPath, string evaluationPath)`.
- Campos privados readonly `catalogReader` y `evaluationReader`, creados sin leer archivos.
- `private static Dictionary<(string CourseCode, int GroupNumber), (Course Course, CourseGroup Group)> BuildIndex(IReadOnlyList<Course> courses, string catalogPath)`.
- `private static CourseSelection ResolveSelection(SelectionRow selection, Dictionary<(string CourseCode, int GroupNumber), (Course Course, CourseGroup Group)> index, string evaluationPath, int ordinal, int selectionNumber)`.

Cliente contra la interfaz:

```csharp
ICombinationSource source = new JsonFilesCombinationAdapter();
CombinationDataset dataset = source.Load(catalogPath, evaluationPath);
```

```mermaid
classDiagram
    class ICombinationSource {
        <<interface>>
        +Load(catalogPath, evaluationPath) CombinationDataset
    }
    class JsonFilesCombinationAdapter {
        -CatalogJsonReader catalogReader
        -EvaluationJsonReader evaluationReader
        +Load(catalogPath, evaluationPath) CombinationDataset
        -BuildIndex(courses, catalogPath) Dictionary
        -ResolveSelection(selection, index, evaluationPath, ordinal, selectionNumber) CourseSelection
    }
    ICombinationSource <|.. JsonFilesCombinationAdapter
    JsonFilesCombinationAdapter --> CatalogJsonReader
    JsonFilesCombinationAdapter --> EvaluationJsonReader
    JsonFilesCombinationAdapter ..> CombinationDataset : construye
    CatalogJsonReader ..> Course
    EvaluationJsonReader ..> EvaluationRow
    EvaluationRow --> SelectionRow
    CombinationDataset "1" *-- "0..*" Combination
    Combination "1" *-- "0..*" CourseSelection
    CourseSelection --> Course
    CourseSelection --> CourseGroup
    Course "1" *-- "0..*" CourseGroup
```

Target: `ICombinationSource`. Adapter: `JsonFilesCombinationAdapter`. Adaptees: lectores y representaciones externas de C y Prolog. Cliente actual: pruebas mediante interfaz; futuro: MainForm, con composición en Program. El patrón adapta representaciones externas a objetos utilizables del dominio, no es únicamente una envoltura de un parser. Los modelos de IO y JSON no aparecen en la firma pública.

## 4. Algoritmo e invariantes

1. Validar ambos argumentos con `ArgumentException.ThrowIfNullOrWhiteSpace` antes de abrir archivos.
2. Cargar catálogo mediante `CatalogJsonReader.Read`. Construir un único diccionario local con clave `(CourseCode, GroupNumber)` y valor `(Course, CourseGroup)`; `TryAdd` rechaza ambigüedad. La igualdad predeterminada de la tupla distingue caso y espacios de las cadenas, con igualdad ordinal.
3. Leer evaluaciones mediante `EvaluationJsonReader.Read`; este valida estructura, suma de créditos y estado/razón. No repetir el análisis ni sustituir datos.
4. Recorrer filas y selecciones en orden original. `TryGetValue` resuelve la clave; comparar créditos y textos (`StringComparison.Ordinal` para carrera y área); comprobar que el grupo seleccionado tiene bloques.
5. Crear `CourseSelection` con las mismas instancias de `Course` y `CourseGroup` del índice. Crear `Combination` con ordinal consecutivo desde 1 y total, estado y razón directamente de la fila. No ordenar, filtrar ni deduplicar.
6. Devolver `new CombinationDataset(combinations)` únicamente tras procesar todas las filas. Las colecciones del dominio son copias defensivas de solo lectura. Dataset y combinaciones vacíos son válidos; un grupo sin sesiones puede existir si no se selecciona. Los créditos cero se conservan.

El índice y los resultados son locales a la llamada. No hay caché de cargas ni publicación de resultados parciales. Una carga fallida no modifica datasets previamente devueltos. La GUI decidirá cómo limpiar su sesión al fallar una nueva carga (E4-09).

Coste promedio del índice: O(G + S) para G grupos y S selecciones; memoria O(G) adicional por índice. No es la complejidad de toda la carga: incluir lectura de archivos, recorrido de cursos y combinaciones, copias del dominio y búsqueda de pertenencia de `CourseSelection` (hasta el número de grupos del curso por selección). No hay mediciones de rendimiento aún.

## 5. Errores y casos límite

| Situación | Código / excepción | FilePath |
|---|---|---|
| Ruta null | `ArgumentNullException` | No aplica; ParamName |
| Ruta vacía/blanca | `ArgumentException` | No aplica; ParamName |
| Referencia ausente o metadatos distintos | `E4_REFERENCE` | Evaluación |
| Curso/grupo duplicado o clave ambigua | `E4_REFERENCE` | Catálogo |
| Grupo seleccionado sin bloques | `E4_SCHEDULE` | Evaluación |
| Archivo inexistente/inaccesible | `E4_INPUT_IO` propagado | Archivo leído |
| JSON inválido o truncado | `E4_JSON_SYNTAX` propagado | Archivo leído |
| Esquema, tipos, razón o suma inválidos | `E4_SCHEMA` propagado | Archivo leído |
| Día/hora/intervalo inválido del catálogo | `E4_SCHEDULE` propagado | Catálogo |

Los errores propios de resolución incluyen ordinal y posición de selección (ambos desde 1), código de curso, grupo y detalle de discrepancia. Los errores de lectores se propagan sin recapturar ni perder `InnerException`. No se transforman en rechazo académico ni en dataset vacío.

## 6. Pruebas y evidencia

Entorno base observado: SDK 10.0.404, MSTest 4.0.2, 170 pruebas aprobadas sin errores. La configuración de KANE3-48 copia fixtures al directorio de salida; se usa `AppContext.BaseDirectory/fixtures`. Los casos negativos usan directorios temporales únicos con limpieza en `finally`, compatibles con la paralelización existente.

| Método de AdapterTests | Casos previstos | Cobertura |
|---|---:|---|
| `LoadsFixturesAndPreservesEverySelection` | 3 | Sintético, IC, IE; orden, todos los campos, razones, horarios e identidad de referencias. |
| `CompositeKeySeparatesCoursesAndSharesInstancesWithoutFilteringDuplicates` | 1 | Mismo grupo distinto curso, mismo curso varios grupos, duplicados de filas y selecciones. |
| `EmptyDatasetAndEmptyCombinationsAreValid` | 1 | Vacíos aceptados/rechazados, ordinales y total cero. |
| `EmptyUnselectedGroupIsAllowedAndExactTextAndTimesArePreserved` | 1 | Grupo vacío no seleccionado, textos exactos, cero créditos, madrugada y sábado. |
| `OverlappingSchedulesAndAcademicVerdictsAreNotReevaluated` | 1 | No recalcula choques ni contenido de razón. |
| `RejectsMissingReferencesAndExactMetadataDifferences` | 11 | Referencias ausentes, diferencias de créditos, carrera, área, caso y espacios. |
| `RejectsSelectedGroupWithoutBlocksEvenForRejectedCombination` | 1 | Horario obligatorio también en combinación rechazada. |
| `RejectsAmbiguousCatalogEvenWhenNoSelections` | 2 | Curso o grupo duplicado, detectado por lector. |
| `FailureInLastCombinationDoesNotPublishPartialDatasetAndNextLoadIsIndependent` | 1 | Fallo tardío, preservación de dataset anterior y recarga independiente. |
| `PropagatesReaderErrors` | 4 | Sintaxis y esquema de ambas fuentes. |
| `PropagatesMissingFileError` | 2 | Archivo inexistente de ambas fuentes. |
| `RejectsIncompatibleRealPair` | 1 | Catálogo IC con evaluación IE. |
| `BlankPathsAreArgumentErrors` | 4 | Rutas vacías y blancas. |
| `NullPathsAreArgumentErrors` | 2 | Rutas nulas. |
| **Total** | **35** | **14 métodos, 28 DataRow y 7 métodos no parametrizados.** |

Las pruebas de fixtures comparan directamente con los JSON, no usan los lectores como oráculo. Se comprueban nombre, código, grupo, créditos, carrera, área, bloques y su orden, ordinal, total, aceptación y payload de razón.

| Par | Combinaciones | Selecciones | Aceptadas | Evidencia independiente (Python) |
|---|---:|---:|---:|---|
| `salida.json` + `evaluacion_prolog_fixture_provisional.json` | 5 | 7 | 2 | 7/7 resueltas, sin discrepancias ni grupos seleccionados vacíos. |
| `salida.json` + `evaluacion_ic.json` | 48 | 240 | 28 | 240/240 resueltas, sin discrepancias ni grupos seleccionados vacíos. |
| `salida_ie.json` + `evaluacion_ie.json` | 248 | 1324 | 162 | Evaluación contada; unión IE pendiente de ejecución local (catálogo IE no disponible en entorno de auditoría). |
| `salida.json` + `evaluacion_ie.json` (negativo) | 248 | 1324 | — | 472 selecciones sin referencia; primera FI2103, grupo 8, combinación 1. |

Los datos Python son comprobaciones independientes de entradas disponibles, no pruebas de ejecución del Adapter ni de procedencia de una corrida. El fixture sintético disponible en auditoría puede diferir en formato del versionado; KANE3-45 documenta equivalencia de contenido.

```powershell
dotnet build CEmestre.sln
dotnet test CEmestre.sln --no-build --filter "FullyQualifiedName~AdapterTests"
dotnet test CEmestre.sln --no-build
```

| Comprobación | Resultado |
|---|---|
| Regresión inicial | 170/170 aprobadas (observado antes de implementar). |
| Compilación del incremento | Pendiente de evidencia. |
| Pruebas específicas | Pendiente; objetivo 35/35. |
| Regresión integrada | Pendiente; objetivo 205/205 si no se añadieron otras pruebas. |
| Advertencias del incremento | Pendiente de evidencia. |
| Revisión de archivos versionados, commit, push y revisión cruzada | Pendiente. |

## 7. Criterios de aceptación

| CA | Auditoría estática | Evidencia de ejecución pendiente |
|---|---|---|
| 1. Interfaz común | Conforme: clase pública implementa Target y no expone JSON ni modelos internos. | Compilación y pruebas contra interfaz. |
| 2. Índice, referencias, metadatos | Conforme: índice local único, referencias originales, igualdad exacta. | Fixtures e identidad; procedencia de corridas limitada por esquemas. |
| 3. Preservación | Conforme: recorrido original, ordinal consecutivo, sin filtros, transferencia de total/estado/razón. | Fixtures, duplicados, vacíos y recarga. |
| 4. Errores atómicos | Conforme: errores contextuales, retorno solo al final, propagación de lectores. | Casos negativos y recuperación. |
| 5. Pruebas y UML | 35 casos preparados; UML en §3; sin GUI ni ordering. | Ejecutar 35 nuevas y regresión total. |

## 8. Precisiones y riesgos respecto al maestro

- Rutas ausentes: se tratan como errores de argumento, igual que KANE3-49. El constructor existente de `DataLoadException` no admite `FilePath` blanco. KANE3-48 intenta construir esa excepción con una ruta blanca y termina lanzando una excepción de argumento; la API del Adapter evita llegar a esa rama. No se cambia el lector ajeno.
- KANE3-48 usa `TryGetProperty`, que no detecta propiedades JSON consumidas repetidas; KANE3-49 sí las rechaza. Además, `File.ReadAllText` no aplica la misma decodificación UTF-8 estricta de KANE3-49. Son riesgos heredados: coordinar endurecimiento y pruebas en el lector, no volver a interpretar JSON en el Adapter. La prueba de catálogos ambiguos cubre cursos/grupos repetidos, no claves JSON duplicadas.
- La rama de `TryAdd` fallido es defensiva; el lector de catálogo ya rechaza esos duplicados antes del índice, por lo que los tests públicos verifican el comportamiento de la API, no fuerzan esa rama privada.
- No se añade `runId`: una coincidencia de referencias y metadatos no demuestra procedencia de la misma ejecución. Seleccionar pares correspondientes y documentar su origen; no inferir equivalencia por nombres de archivos.
- No hay divergencia de firma ni de responsabilidades del Adapter respecto a §10 del maestro.

## 9. Limitaciones, integración y siguientes pasos

1. Ejecutar y registrar compilación, pruebas específicas, regresión, advertencias y diff final local antes de cerrar esta historia. Esta auditoría corresponde al ZIP de implementación, no a cambios locales posteriores no compartidos.
2. Publicar `feature/KANE3-50` con los dos archivos nuevos y este contrato, tras completar evidencia. Revisión cruzada pendiente. No se presupone merge a main.
3. Propuesta para el equipo: usar `integration/etapa4` como base común para historias dependientes y reunir incrementos probados antes de integrar a `main`. Las historias independientes pueden avanzar en paralelo. Confirmar rama y política con el equipo; conservar historial y no revertir merges anteriores.
4. E4-09 consumirá `ICombinationSource` y conectará la carga con la sesión y GUI. E4-11 verificará dos corridas reales de las cuatro etapas, procedencia, rendimiento y publicación; los fixtures no sustituyen esa evidencia. No certificar E4-11 con esta historia.
