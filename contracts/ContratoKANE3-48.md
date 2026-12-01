# Contrato KANE3-48 (E4-03) — Leer catálogo de C

## 1. Propósito, alcance y estado real
Lee el catálogo JSON 3.0 generado por C y lo convierte en objetos `Course` con sus grupos y
sesiones exactas. Estado: **implementado y probado** (87 pruebas MSTest verdes, 17 de esta historia).
No lee la salida de Prolog ni construye el índice de unión (pertenece a E4-05).

## 2. Archivos modificados y dependencias
| Archivo | Cambio |
|---|---|
| `src/CEmestre.Core/IO/CatalogJsonReader.cs` | Nuevo. `internal sealed` |
| `tests/CEmestre.Core.Tests/IO/CatalogJsonReaderTests.cs` | Nuevo |
| `tests/CEmestre.Core.Tests/CEmestre.Core.Tests.csproj` | Copia `tests/fixtures/**` a la salida de pruebas |

Dependencias: solo `CEmestre.Core.Domain`, `DataLoadException` y BCL (`System.Text.Json`).

## 3. API implementada
```csharp
internal sealed class CatalogJsonReader
{
    internal IReadOnlyList<Course> Read(string path);
}
```
Accesible desde las pruebas mediante `InternalsVisibleTo` (definido en E4-02).

## 4. Algoritmo, reglas e invariantes
- Lee el archivo como UTF-8 y lo analiza con `JsonDocument`; no deserializa a clases ni usa valores por defecto.
- `schemaVersion` debe ser exactamente el string `"3.0"`.
- Campos leídos por curso: `codigo`, `nombre`, `carrera`, `area` (string no blanco), `creditos` (entero ≥ 0), `grupos` (arreglo).
  Por grupo: `numero` (entero > 0), `horarios` (arreglo). Por horario: `dia`, `inicio`, `fin`.
- Se ignoran `plan` y los campos no requeridos (`semestre`, `requisitos`, `correquisitos`, `correquisitosPendientes`, `tieneChoque`, `choques`, `puedeMatricular`).
- Días `LUN`…`SAB` → `WeekDay.Monday`…`Saturday`. Horas `HH:mm` exactas (dos dígitos, sin signo) → minutos desde 00:00; 00:00–23:59, sin 24:00; inicio < fin.
- Texto sin trim ni cambio de mayúsculas. Se conservan madrugada, sábado, varias sesiones y cursos de 0 créditos.
- Unicidad de cursos y de grupos por curso con `HashSet` locales; no se guarda ningún índice.
- Las `ArgumentException` del dominio se traducen a `DataLoadException`; no escapan al llamador.

## 5. Errores
| Código | Casos |
|---|---|
| `E4_INPUT_IO` | ruta vacía, archivo inexistente o inaccesible |
| `E4_JSON_SYNTAX` | JSON mal formado o truncado |
| `E4_SCHEMA` | raíz no objeto, versión distinta o ausente, campo faltante, tipo incorrecto, texto en blanco, créditos negativos, grupo ≤ 0 |
| `E4_REFERENCE` | curso duplicado, grupo duplicado dentro de un curso |
| `E4_SCHEDULE` | día inválido, hora con formato o rango inválido, inicio ≥ fin |

Cada mensaje indica el contexto (índice o código del curso, grupo, horario y campo).

## 6. Pruebas
Comando: `dotnet test CEmestre.sln` (SDK 10.0.404).
Resultado observado: **87 correctas, 0 con errores** (70 previas + 17 nuevas).

| Prueba | Verifica |
|---|---|
| Catálogo real `fixtures/real/salida.json` | 61 cursos; CE1101 con nombre, 3 créditos, carrera/área y grupo 1 JUE y MAR 450–560; CS1502 con nombre completo; existen cursos de 0 créditos |
| Sábado y madrugada | `SAB 00:30–02:20` → 30–140 minutos |
| Archivo inexistente | `E4_INPUT_IO` |
| JSON truncado | `E4_JSON_SYNTAX` |
| Versión "1.0", versión ausente, curso sin `area`, créditos string, créditos −1, grupo 0 | `E4_SCHEMA` |
| Día `DOM`; horas `7:30`, `24:00`; intervalo invertido e igual (4 casos) | `E4_SCHEDULE` |
| Curso duplicado, grupo duplicado | `E4_REFERENCE` |

## 7. Criterios de aceptación
| # | Estado | Evidencia |
|---|---|---|
| 1 | Cumplido | Reader internal con la firma acordada; UTF-8, versión 3.0, tipos exactos (§3, §4) |
| 2 | Cumplido | Días y horas a minutos; madrugada, sábado y 0 créditos probados; texto sin modificar |
| 3 | Cumplido | Todos los errores listados en §5 con prueba |
| 4 | Cumplido | Devuelve la lista de cursos; solo `HashSet` locales |
| 5 | Cumplido | Catálogo real y fixtures negativos; no lee Prolog |

## 8. Divergencias del maestro
- Grupo con número ≤ 0 se clasifica como `E4_SCHEMA` (valor inválido de campo), no como `E4_SCHEDULE`.

## 9. Limitaciones y siguientes pasos
- Se probó con el catálogo IC; el de IE (`salida_ie.json`) se usará en E4-05 y E4-11.
- E4-05 construirá el índice `(código, grupo)` sobre la lista que devuelve este lector.
