# Contrato KANE3-49 (E4-04) — Leer evaluaciones de Prolog

## 1. Propósito, alcance y estado real

Leer la salida JSON 1.0 de Prolog y conservar sus resultados de política para el futuro Adapter, sin ejecutar reglas académicas, consultar el catálogo, construir horarios ni modificar veredictos.

**Estado:** implementado y probado en el equipo del integrante (Windows, SDK 10.0.404, MSTest 4.0.2). Las 83 pruebas nuevas y las 70 anteriores fueron aprobadas. La advertencia MSTEST0037 fue corregida según confirmación del integrante. Pendientes: revisión del diff final local, commit, publicación y revisión del equipo. No se certifica todavía E4-11.

Rama `feature/KANE3-49`, creada sin tracking desde `origin/feature/KANE3-47`, commit base `68a582f6999a2c0b9ab37a0551383b2d94a3b969`. Dependencias E4-00/KANE3-45 y E4-02/KANE3-47; infraestructura KANE3-46. KANE3-48 no es dependencia para implementar este lector.

## 2. Archivos y dependencias

| Archivo nuevo | Namespace / función |
|---|---|
| `src/CEmestre.Core/IO/EvaluationJsonReader.cs` | `CEmestre.Core.IO`; lector |
| `src/CEmestre.Core/IO/Models/SelectionRow.cs` | `CEmestre.Core.IO.Models`; selección sin resolver |
| `src/CEmestre.Core/IO/Models/EvaluationRow.cs` | `CEmestre.Core.IO.Models`; evaluación |
| `tests/CEmestre.Core.Tests/IO/EvaluationJsonReaderTests.cs` | `CEmestre.Core.Tests.IO`; 75 casos |
| `tests/CEmestre.Core.Tests/IO/EvaluationRowTests.cs` | `CEmestre.Core.Tests.IO`; 8 casos |
| `contracts/ContratoKANE3-49.md` | Este contrato |

Se reutilizan `RejectionReason`, `RejectionKind`, `DomainGuard.CopyWithoutNulls`, `DataLoadException` e `InternalsVisibleTo` de KANE3-47. BCL: `System.Text.Json`, `System.Text`, `System.IO` y `System.Security`. No se requieren cambios al dominio, los proyectos, sus referencias, la GUI ni los fixtures existentes.

## 3. API interna implementada

Todas las clases siguientes son `internal sealed`. Constructores, método de lectura y propiedades son internos; propiedades get-only. No se añade API pública.

| Tipo | Firma |
|---|---|
| `EvaluationJsonReader` | constructor implícito sin parámetros; `internal IReadOnlyList<EvaluationRow> Read(string path)` |
| `SelectionRow` | `SelectionRow(string courseCode, int groupNumber, int credits, string career, string area)` |
| `EvaluationRow` | `EvaluationRow(IReadOnlyList<SelectionRow> selections, int totalCredits, bool isAccepted, RejectionReason? reason)` |

| Modelo | Propiedad | Tipo | Campo JSON |
|---|---|---|---|
| SelectionRow | CourseCode | string | curso |
| SelectionRow | GroupNumber | int | grupo |
| SelectionRow | Credits | int | creditos |
| SelectionRow | Career | string | carrera |
| SelectionRow | Area | string | area |
| EvaluationRow | Selections | IReadOnlyList&lt;SelectionRow&gt; | selecciones |
| EvaluationRow | TotalCredits | int | creditosTotales |
| EvaluationRow | IsAccepted | bool | cumple |
| EvaluationRow | Reason | RejectionReason? | razon |

```mermaid
classDiagram
    EvaluationJsonReader ..> EvaluationRow : construye
    EvaluationJsonReader ..> SelectionRow : construye
    EvaluationJsonReader ..> DataLoadException : informa error
    EvaluationRow "1" *-- "0..*" SelectionRow
    EvaluationRow "1" --> "0..1" RejectionReason
    RejectionReason --> RejectionKind
```

Ejemplo para el futuro Adapter (no es una implementación del Adapter):

```csharp
var reader = new EvaluationJsonReader();
IReadOnlyList<EvaluationRow> evaluations = reader.Read(evaluationPath);
```

La lista conserva orden y cantidad. No hay ordinal en EvaluationRow: se asignará 1..N en E4-05. No se exponen `JsonElement` ni recursos del documento JSON.

## 4. Algoritmos, reglas e invariantes

1. `Read` valida argumento, lee bytes mediante `File.ReadAllBytes`, decodifica UTF-8 estricto (BOM opcional) y analiza con `JsonDocument.Parse`. El documento se libera con `using`.
2. `ReadDocument` exige objeto raíz, `schemaVersion` string exactamente `"1.0"` y array `combinaciones`. Recorre el array en orden y devuelve `Array.AsReadOnly(rows.ToArray())` solo si termina correctamente.
3. `ReadEvaluation` exige `selecciones` array, `creditosTotales` Int32 no negativo, `cumple` booleano y `razon` presente. Interpreta la razón, recorre selecciones y acumula créditos con `long`.
4. `ReadSelection` exige `curso`, `carrera`, `area` como strings no blancos, `grupo` Int32 positivo y `creditos` Int32 no negativo. No aplica trim, cambios de caso ni normalización.
5. Si la suma no coincide con el total declarado, se lanza error de esquema. No se sustituye el total. Un array vacío requiere total 0. Se conservan duplicados de combinaciones y selecciones; no hay ordenamiento ni filtros.
6. `Required` comprueba objeto, presencia y aparición única de la propiedad consumida, por nombre exacto (`NameEquals`). Los campos adicionales no consumidos se ignoran. El orden de las propiedades JSON es irrelevante. `ReadText`, `ReadInteger`, `ReadBoolean`, `ReadArray` validan tipo y rango explícitos.

Fragmento de integridad del lector:

```csharp
long sum = 0;
foreach (JsonElement selection in selections.EnumerateArray())
{
    SelectionRow row = ReadSelection(selection, path, $"{location}.selecciones[{rows.Count}]");
    sum += row.Credits;
    rows.Add(row);
}
if (sum != totalCredits)
    throw SchemaError(path, $"{location}.creditosTotales",
        $"el total declarado ({totalCredits}) no coincide con la suma ({sum}).");
```

`SelectionRow` valida los argumentos del constructor. `EvaluationRow` exige total no negativo, `isAccepted == (reason is null)` y una colección sin nulls; hace copia defensiva con `DomainGuard.CopyWithoutNulls`. El modelo conserva el total recibido sin recalcularlo; la integridad de la suma se verifica en el lector, no se duplica en el modelo. Las colecciones resultantes son de solo lectura.

### Razones

| JSON `codigo` | Payload requerido | Construcción reutilizada |
|---|---|---|
| BALANCE_CARRERA | carrera | RejectionReason.ForCareerBalance(career) |
| LIMITE_AREA | area | RejectionReason.ForAreaLimit(area) |
| INCOMPATIBILIDAD | cursoA, cursoB | RejectionReason.ForIncompatibility(courseA, courseB) |

Aceptada: `razon` presente con null explícito. Rechazada: objeto con código conocido y payload no blanco. Los otros atributos de RejectionReason quedan null. No se verifica que el payload corresponda a una política aplicable, a cursos presentes en la combinación, ni se cambia el orden cursoA/cursoB. Una combinación vacía rechazada con razón estructuralmente válida también se conserva. El switch de códigos es traducción de formato, no ejecución de reglas ni patrón adicional.

## 5. Errores y casos límite

| Código / excepción | Situación |
|---|---|
| `DataLoadException.InputIo` (`E4_INPUT_IO`) | Archivo inexistente, directorio usado como archivo, fallo de acceso o lectura. Conserva FilePath e InnerException. |
| `DataLoadException.JsonSyntax` (`E4_JSON_SYNTAX`) | JSON inválido/truncado o bytes UTF-8 inválidos. Conserva causa. |
| `DataLoadException.Schema` (`E4_SCHEMA`) | Objeto/versión/tipo/campo/rango incorrecto, duplicado consumido, razón contradictoria o desconocida, suma incongruente. |
| `ArgumentNullException` / `ArgumentException` | Ruta nula o blanca: uso incorrecto de API, antes de abrir archivo. |

Errores de esquema incluyen ubicación JSON con índices base cero, por ejemplo `$.combinaciones[1].selecciones[0].grupo`. Los nombres o textos JSON que provocan InvalidOperationException durante su extracción se clasifican como Schema. No se capturan indiscriminadamente errores de programación ni se devuelven filas parciales. `E4_REFERENCE` y `E4_SCHEDULE` no se generan aquí.

Rangos: Int32, grupo > 0, créditos >= 0, se rechazan fracciones y números fuera de rango. La suma usa `long`, sin convertir de vuelta a int. Se prueba int.MaxValue y una suma de 4294967296 que desbordaría un int. Campos extra no consumidos, incluso dentro de razones, no se interpretan ni se preservan como extensión arbitraria; el payload preservado es el definido por el esquema.

## 6. Pruebas y evidencia

Fixtures ya versionados según KANE3-45 y confirmados por listado local:

| Fixture | Combinaciones | Aceptadas | Balance | Área | Incompatibilidad | Selecciones |
|---|---:|---:|---:|---:|---:|---:|
| `tests/fixtures/real/evaluacion_ic.json` | 48 | 28 | 16 | 1 | 3 | 240 |
| `tests/fixtures/real/evaluacion_ie.json` | 248 | 162 | 24 | 14 | 48 | 1324 |
| `tests/fixtures/synthetic/evaluacion_prolog_fixture_provisional.json` | 5 | 2 | 1 | 1 | 1 | 7 |
| Real total (sin sintético) | 296 | 190 | 40 | 15 | 51 | 1564 |

Los recuentos reales se contrastaron con los dos JSON suministrados. Los tests comparan todas las filas por posición, total, estado, cada selección y cada atributo de razón con el JSON original, además de los recuentos esperados. El sintético sigue siendo ficticio; no es una ejecución de política.

| Clase de prueba | Cobertura | Casos |
|---|---|---:|
| EvaluationJsonReaderTests | Tres fixtures, vacíos, duplicados y orden, textos exactos, extras, razones, campos ausentes, tipos/rangos, atomicidad, overflow, JSON truncado, UTF-8, archivos y rutas | 75 |
| EvaluationRowTests | Metadatos exactos, cero créditos, números/textos inválidos, copia defensiva, nulls, estado contradictorio y vacíos | 8 |
| Regresión KANE3-47 | Dominio, API común, sorter, WeeklyBlock | 70 |
| Total | 22 métodos nuevos parametrizados donde corresponde | 153 |

Las pruebas negativas crean archivos temporales con GUID y limpieza en `finally`. Los fixtures se localizan ascendiendo desde `AppContext.BaseDirectory` hasta encontrar la ruta `tests/fixtures/...`; no se introdujeron rutas absolutas ni cambios al csproj. Se observaron 24 workers, MethodLevel. La prueba de salida Racket usa un ejemplo sintético representativo de un JSON 2.0 sin evaluación; no ejecuta Racket.

Comandos desde la raíz:

```powershell
dotnet build CEmestre.sln
dotnet test CEmestre.sln --no-build --filter "FullyQualifiedName~EvaluationJsonReaderTests|FullyQualifiedName~EvaluationRowTests"
dotnet test CEmestre.sln --no-build
```

Evidencia proporcionada por el integrante:
- Base KANE3-47: build correcto y 70/70 pruebas (0 fallos, 0 omitidas).
- Primera compilación con KANE3-49: correcta; una advertencia MSTEST0037 en EvaluationJsonReaderTests.cs, línea 339.
- Suite específica: 83/83 correctas, 0 fallos, 0 omitidas (0.6 s informado por el runner; no es benchmark de carga).
- Corrección indicada: `Assert.IsTrue(offset >= 0)` por `Assert.IsGreaterThanOrEqualTo(0, offset)` en `Utf8BomIsAcceptedAndInvalidUtf8IsNotReplaced`.
- Integrante confirma corrección de la advertencia y regresión final de 153 pruebas correctas. No se recibió el log completo final ni el diff local posterior a la corrección; no se inventan tiempos ni recuentos adicionales de advertencias.

## 7. Criterios de aceptación

| # | Estado funcional | Evidencia |
|---|---|---|
| 1 | Cumplido | Firma acordada, preservación campo a campo de los tres fixtures, ausencia vs null. |
| 2 | Cumplido | Tres razones, errores de estructura/versión, estado contradictorio, caso representativo Racket sin evaluación, archivo inexistente/directorio y JSON truncado. |
| 3 | Cumplido | Suma segura, cero, vacíos, total original, clasificación de errores. |
| 4 | Cumplido | 83 casos nuevos; no hay referencias a catálogo ni GUI. |
| 5 | Cumplido para muestras reales disponibles | Dos salidas Prolog 1.0 leídas y contrastadas, más fixture sintético. E4-11 sigue pendiente de ejecución integrada y revisión real de productores. |

Cierre funcional no equivale a cierre administrativo: falta revisar diff, commit, push y revisión del equipo.

## 8. Precisiones respecto al maestro

- KANE3-45 confirma que ya hay exportaciones reales 1.0. KANE3-49 verifica compatibilidad con los dos archivos disponibles; actualiza la incertidumbre de la frontera Prolog del maestro §8, sin cambiar el esquema ni la API. No se afirma compatibilidad universal con futuras exportaciones.
- Propiedades consumidas duplicadas se rechazan como Schema, incluso si los valores coinciden. Campos ajenos al contrato se ignoran, como establece el maestro.
- UTF-8 estricto con BOM opcional; se rechaza codificación inválida en vez de sustituir caracteres. Se usan las opciones predeterminadas de JsonDocument (no se habilitan comentarios ni comas finales).
- Rutas nulas/blancas son errores de argumento por el contrato de DataLoadException de KANE3-47. Rutas no blancas con fallo de lectura se clasifican como InputIo.
- Se usan clases internas selladas, helpers privados y `DomainGuard` existente; no se modifica ninguna firma compartida ni se crean dependencias adicionales. No hay cambio arquitectónico que requiera una nueva interfaz.

## 9. Limitaciones, integración y siguientes pasos

- E4-05 debe consumir `new EvaluationJsonReader().Read(evaluationPath)` y resolver `(CourseCode, GroupNumber)` contra el índice único del catálogo. Comparar créditos, carrera y área exactamente, comprobar bloques de grupos seleccionados, reutilizar instancias del catálogo y asignar ordinal 1..N. No recalcular estado, razón ni total. No volver público el lector para la GUI; el consumidor público es ICombinationSource.
- KANE3-49 no certifica coincidencia entre los catálogos y las evaluaciones, ni identidad de corrida. Eso corresponde al Adapter y E4-11. No introduce `runId` ni asume que cualquier catálogo que tenga los mismos códigos pertenece a la misma ejecución.
- El lector carga bytes, string, documento y modelos en memoria durante la lectura; conserva solo los modelos al retornar. No hay streaming, límites de rendimiento medidos ni benchmark. Evaluar memoria y tiempo en E4-11 con datos representativos antes de optimizar.
- No se ha probado Release, publicación self-contained, GUI ni ejecución completa C → Racket → Prolog → C# en esta historia. No se ha realizado una ejecución independiente del SDK por parte del asistente; la evidencia C# procede del integrante.
- Si cambia el esquema productor, revisar con el responsable, ajustar o reabrir esta historia y repetir regresión; no reinterpretar políticas en C#.
- Antes de integrar, revisar también las convenciones del lector de catálogo KANE3-48. No unificar helpers ni cambiar APIs de ambas ramas sin coordinación. No se ha inspeccionado código de KANE3-48 en esta revisión.
- Publicar `feature/KANE3-49` y revisar con el equipo según la estrategia de ramas acordada. No hacer merge automático a main. Registrar commit real y revisión en este contrato si corresponde.
