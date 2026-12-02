# Contrato KANE3-51 (E4-06) — Ordenar por criterios intercambiables (Strategy)

## 1. Propósito, alcance y estado real
Implementa las cuatro estrategias concretas de `IOrderingCriterion` que usa `CombinationSorter`
(E4-02) para ordenar combinaciones. Estado: **implementado y probado** (176 pruebas MSTest verdes
en la solución, 6 de esta historia). No modifica el sorter ni el dominio.

## 2. Archivos modificados y dependencias
| Archivo | Cambio |
|---|---|
| `src/CEmestre.Core/Ordering/FewerDaysCriterion.cs` | Nuevo |
| `src/CEmestre.Core/Ordering/FewerGapsCriterion.cs` | Nuevo |
| `src/CEmestre.Core/Ordering/EarlierAverageStartCriterion.cs` | Nuevo |
| `src/CEmestre.Core/Ordering/ShorterLongestDayCriterion.cs` | Nuevo |
| `tests/CEmestre.Core.Tests/Ordering/OrderingCriteriaTests.cs` | Nuevo |

Dependencias: solo `CEmestre.Core.Domain` y BCL. El test del fixture usa además `CatalogJsonReader` (KANE3-48).

## 3. API implementada
Cuatro clases `public sealed`, sin estado y con constructor sin parámetros, que implementan:

```csharp
public interface IOrderingCriterion
{
    string Id { get; }
    string Label { get; }
    decimal? Score(Combination combination);   // menor es mejor
}
```

| Clase | Id | Label |
|---|---|---|
| `FewerDaysCriterion` | `days` | Menos días |
| `FewerGapsCriterion` | `gaps` | Menos huecos |
| `EarlierAverageStartCriterion` | `average-start` | Inicio promedio más temprano |
| `ShorterLongestDayCriterion` | `longest-day` | Menor jornada máxima |

```mermaid
classDiagram
 class IOrderingCriterion {
  <<interface>>
  +Id string
  +Label string
  +Score(Combination) decimal?
 }
 IOrderingCriterion <|.. FewerDaysCriterion
 IOrderingCriterion <|.. FewerGapsCriterion
 IOrderingCriterion <|.. EarlierAverageStartCriterion
 IOrderingCriterion <|.. ShorterLongestDayCriterion
 CombinationSorter ..> IOrderingCriterion
 CombinationSorter ..> Combination
```

## 4. Algoritmos
Todas recorren los bloques de `Selection.Group.Blocks`. No usan `IsAccepted` ni `Reason` y no detectan choques.

- **Días:** cantidad de días distintos con al menos un bloque.
- **Huecos:** por día, bloques ordenados por inicio y fin; `finOcupado` = fin del primero; para cada siguiente se suma `max(0, inicio − finOcupado)` y `finOcupado = max(finOcupado, fin)`. No cuenta antes del primero, después del último ni entre días; bloques contiguos o contenidos dan 0.
- **Inicio promedio:** promedio decimal, sin redondear, del primer inicio de cada día ocupado.
- **Jornada máxima:** máximo, entre días, de `último fin − primer inicio` (incluye huecos).

| Combinación vacía | Días 0 · Huecos 0 · Inicio `null` · Jornada 0 |
|---|---|

El orden lo aplica `CombinationSorter` (E4-02): no vacías antes que vacías, número antes que `null`,
score ascendente y empate por ordinal.

## 5. Errores y casos límite
- `Score(null)` lanza `ArgumentNullException`.
- Sábado cuenta como un día más.
- Intervalos superpuestos no generan huecos negativos ni se tratan como choque.

## 6. Pruebas
Comando: `dotnet test CEmestre.sln`. Resultado observado: **176 correctas, 0 con errores**.

| Prueba | Verifica |
|---|---|
| Metadatos | Id y Label de las cuatro, usadas como `IOrderingCriterion` |
| Ejemplos A–D (maestro §11) | Scores A 2/120/540/240, B 1/0/540/120, C 3/0/460/60, D 0/0/null/0; órdenes días B A C D, huecos B C A D, inicio C A B D, jornada C B A D |
| Huecos | separación de 10 min = 10; contiguos = 0; contenido = 0; días distintos = 0 |
| Sábado | cuenta como día ocupado |
| Sorter | conserva aceptadas y rechazadas con su razón; no muta la lista de entrada |
| Fixture provisional (maestro §15.1) | con el catálogo real: días 2,2,2,4,0; huecos 800,0,20,0,0; inicio 450,450,450,705,null; jornada 620,110,230,110,0 y sus órdenes |

## 7. Criterios de aceptación
| # | Estado | Evidencia |
|---|---|---|
| 1 | Cumplido | Cuatro implementaciones con Id y Label del maestro |
| 2 | Cumplido | Algoritmos de §4; no cuentan noches ni evalúan choques |
| 3 | Cumplido | El sorter de E4-02 aplica las cuatro sin cambios, conserva estado y razón; vacías al final y empate por ordinal |
| 4 | Cumplido | Tests A–D, fixture provisional y casos límite de §6 |
| 5 | Cumplido | Contrato, UML (§3) y uso polimórfico a través de la interfaz |

## 8. Divergencias del maestro
Ninguna.

## 9. Limitaciones y siguientes pasos
- E4-08 (`ExplorerSession`) y E4-09 (selector de la GUI) consumen estas estrategias; "Menos días" es el criterio por defecto.
