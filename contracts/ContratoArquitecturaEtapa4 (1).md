# Contrato maestro integral — CEmestre Etapa 4 (C#)

**Versión:** 1.1 · 26 de noviembre de 2026 (consolidación documental)  
**Estado:** línea base de diseño para iniciar desarrollo; no certifica implementación.  
**Equipo:** tres integrantes. **Lenguaje:** C#. **Paradigma:** POO.  
**Ubicación normativa:** `contracts/ContratoArquitecturaEtapa4.md`. Incluye arquitectura, backlog, auditoría, datos de frontera, protocolo de equipo/IA y criterios de aceptación. Los archivos JSON siguen siendo insumos ejecutables independientes.

## 0. Cómo utilizar este documento

Este archivo es la referencia única de planificación para los tres integrantes y sus asistentes de programación. Reúne los documentos v1.0 de arquitectura, backlog y auditoría; no hace falta mantener copias separadas de esos tres documentos. Las referencias oficiales y los contratos individuales reales siguen siendo fuentes de evidencia, no duplicaciones de la planificación. Conservar los IDs E4; una historia planificada no equivale a código existente. Leer §1–8 para contexto común, el módulo pertinente en §9–14, las pruebas en §15, la historia concreta en §20.4 y sus dependencias en §20.5, el procedimiento de trabajo en §22 y las evidencias/pendientes en §21. 

**Estado al inicializar:** estructura local creada y el usuario confirmó existencia de `README.md`, `.gitignore`, `global.json` y un maestro anterior. No hay evidencia de solución definitiva, primer commit, push o remoto correcto; los dos JSON faltaban en la estructura local observada. El nombre del repo local es `CEmestre-Etapa4`. No afirmar que el remoto esté creado/conectado. E4-00 puede cerrar al compartir y revisar el contrato provisional; E4-01 requiere implementación y pruebas en el repo definitivo. Prolog continúa en paralelo. No asignar identidades, horas ni puntos de historia ficticios.

## 1. Propósito y gobierno del contrato

Integrar los resultados de C, Racket y Prolog en una aplicación Windows Forms que permita explorar, ordenar y visualizar combinaciones evaluadas. Este maestro es evolutivo. Prioridad: enunciado oficial > contrato de datos acordado con productores > maestro y criterios de aceptación > decisiones de implementación documentadas. Los contratos individuales describen el código realmente entregado, pruebas, dependencias y divergencias justificadas. No se modifica código correcto solo para ajustarlo a una propuesta antigua. Los cambios a interfaces o esquemas requieren coordinación con consumidores, revisión, actualización de pruebas y del maestro.

Estados: **verificado** (archivo o evidencia disponible), **diseñado** (decisión de arquitectura, no código probado), **provisional** (depende del productor). No confundirlos. La revisión local de infraestructura se completó en una solución temporal; no es una prueba del software definitivo.

## 2. Alcance y trazabilidad oficial

| ID | Requisito | Historia/evidencia |
|---|---|---|
| RF-01 | Cargar archivos y unificar objetos | E4-03, 04, 05, 09 |
| RF-02 | Clases con encapsulamiento | E4-02, tests y UML |
| RF-03 | Interfaz/clase abstracta con ≥2 implementaciones y polimorfismo real | E4-06 |
| RF-04 | Criterios intercambiables | E4-06: cuatro aprobados |
| RF-05 | Dos patrones permitidos, no Singleton | E4-05 Adapter y E4-06 Strategy |
| RF-06 | Todas las válidas y rechazadas con razón | E4-08, 09 |
| RF-07 | Selector de criterio | E4-08, 09 |
| RF-08 | Horario semanal de selección | E4-07, 09 |
| RF-09 | Código, nombre completo, grupo y bloque según día/hora | E4-07, 09 |
| RF-10 | Integración real y defensa con parámetros cambiantes | E4-11, 14 |
| RF-11 | Observer adicional para equipos de cuatro | N/A (E4-10 excluida) |
| RNF-01 | Organización equivalente a paquetes | Namespaces, solución y proyectos E4-01 |
| RNF-02 | Ejecución reproducible | CLI y publicación Windows x64, E4-01/11 |
| RNF-03 | Commits significativos de todos | Todas las historias y E4-14 |
| ENT-01/02 | PDF de DI y PDF de AC | E4-12/13 |

Rúbrica base: carga/adaptación 8.7, dominio/POO 25, patrones 20, GUI 20, integración 8.7, repositorio 17.6 (total 100). El enunciado §7.3 autoriza Java o C#; `java -jar` se adapta a CLI/publicación de .NET. La modalidad exacta de entrega debe constar en README. Último commit: 2-dic-2026; los dos PDF se entregan ese día a las 08:00 por TEC-Digital. El código que no compila obtiene cero; todos deben poder explicar y modificar el código en defensa.

**Exclusiones:** no generar combinaciones, validar requisitos/correquisitos, recalcular choques, aplicar política académica, editar preferencias ni catálogo, lanzar automáticamente las etapas anteriores, introducir matrícula real, base de datos, web, autenticación, exportación adicional o extender a diez semestres. La etapa 4 es un explorador, no un motor académico.

## 3. Flujo y fuentes de autoridad

```mermaid
flowchart LR
 C[C: catálogo procesado] --> R[Racket: generar y filtrar]
 R --> P[Prolog: evaluar]
 P --> A[C#: Adapter]
 C --> A
 A --> D[Dataset de dominio]
 D --> S[Strategy y sesión]
 S --> U[Windows Forms]
```

Cada etapa es un programa independiente que lee/escribe archivos. C es autoridad de nombres y horarios; Prolog es autoridad del resultado, razón, selecciones y total de créditos conservados. Créditos individuales, carrera y área deben coincidir entre fuentes según el contrato provisional. C es opcional en el enunciado, pero necesario para el diseño seleccionado porque el JSON previsto de Prolog carece de nombres y horarios. Los archivos deben provenir de la misma corrida: una igualdad de metadatos no demuestra que los horarios no cambiaron. Organizar por carpeta de corrida, conservar entradas, salidas y comandos; no inventar un identificador compartido ni alterar productores unilateralmente.

## 4. Alternativas de diseño (insumo para DI)

### 4.1 Integración de dos archivos (elegida)
```mermaid
flowchart LR
 C[Catálogo] --> I[Índice curso/grupo]
 P[Evaluaciones] --> A[Adapter]
 I --> A
 A --> D[Dominio]
 D --> U[GUI]
```
### 4.2 JSON autocontenido producido aguas arriba (alternativa viable)
```mermaid
flowchart LR
 C[Catálogo] --> E[Productores propagan nombres y horarios]
 E --> P[Evaluación autocontenida]
 P --> A[Adapter C#]
 A --> U[GUI]
```

| Criterio | Dos archivos | Autocontenido |
|---|---|---|
| Cambio a etapas previas | Menor con contratos compatibles | Requiere acordar y probar nueva salida |
| Procedencia | Requiere misma corrida | Menor riesgo al elegir un archivo |
| Volumen | Reutiliza catálogo en memoria | Puede repetir datos por selección |
| Responsabilidades | C# adapta datos de presentación | Productores propagan más datos |
| Decisión | Elegida por menor impacto | Reevaluar si exportación final ya es autocontenida |

WinForms vs WPF: ambas permiten POO y GUI Windows; WinForms usa controles/eventos y diseñador, WPF XAML/binding/plantillas. WinForms elegido por alcance reducido y curva de aprendizaje prevista, validación local del diseñador. No se han medido tiempos comparativos. Para DI registrar evidencia objetiva, recursos, accesibilidad, reutilización de equipos y factores sociales/ambientales pertinentes; justificar factores no aplicables sin inventar efectos. Estos diagramas son de diseño, no del código final.

## 5. Entorno e infraestructura

| Componente | Contrato |
|---|---|
| SDK | .NET 10 LTS, referencia 10.0.404 |
| global.json | version 10.0.404, rollForward latestPatch, allowPrerelease false |
| Core / Tests | net10.0 |
| Desktop | net10.0-windows; UseWindowsForms true; WinExe |
| IDE gráfico | Visual Studio Community 2026 Insiders con ManagedDesktop; decisión explícita del usuario |
| Editor alternativo | VS Code, extensión ms-dotnettools.csharp |
| Tests | MSTest |
| JSON | System.Text.Json, sin dependencia adicional |
| Distribución | Self-contained win-x64; carpeta completa, no solo exe |
| Git | Repositorio independiente de etapa 4; remoto por confirmar; main e integration/etapa4 acordadas como propuesta operativa |

```json
{"sdk":{"version":"10.0.404","rollForward":"latestPatch","allowPrerelease":false}}
```

`latestPatch` permite parches posteriores de 10.0.4xx, no saltar a 11. El campo allowPrerelease=false explicita la intención de SDK estable; añadido de configuración a verificar en E4-01 (la prueba temporal usó version y rollForward). Insiders es preliminar: no usar características exclusivas/experimentales. Mantener CLI como ruta independiente del IDE. Validado localmente por usuario: selección 10.0.404, solución `.sln` con tres proyectos, referencias, diseñador, botón que invoca Core, MSTest 1/1, build Debug/Release, publicación y ejecución del exe. Pendiente replicar en equipos restantes y de defensa. No afirmar compatibilidad de todos los equipos todavía.

Comandos objetivo desde raíz de repositorio una vez creado (no son evidencia de ejecución en repo final):
```powershell
dotnet --version
dotnet restore CEmestre.sln
dotnet build CEmestre.sln -c Release
dotnet test CEmestre.sln -c Release
dotnet run --project src/CEmestre.Desktop/CEmestre.Desktop.csproj
dotnet publish src/CEmestre.Desktop/CEmestre.Desktop.csproj -c Release -r win-x64 --self-contained true -o artifacts/publish/win-x64
& .\artifacts\publish\win-x64\CEmestre.Desktop.exe
```
El `AssemblyName` debe permitir ese nombre o README reflejar el nombre efectivamente generado. No guardar bin, obj, .vs, .user ni artifacts en Git. No rutas absolutas de un integrante en código/configuración.

## 6. Repositorio y dependencias

```text
CEmestre.sln
 global.json
 .gitignore
 README.md
 AGENTS.md (opcional: enlace al maestro)
 src/
   CEmestre.Core/
     Domain/ (7 clases, 2 enums)
     IO/ (interfaces, readers, adapter, error, Models/)
     Ordering/ (interfaz, sorter, 4 estrategias)
     Application/ExplorerSession.cs
     Presentation/ (WeeklyBlock, projector, formatter)
   CEmestre.Desktop/
     Program.cs
     MainForm.cs / MainForm.Designer.cs / MainForm.resx (si generado)
     Controls/WeeklyScheduleControl.cs / .Designer.cs / .resx (si generado)
 tests/
   CEmestre.Core.Tests/ (Domain, IO, Ordering, Application, Presentation, Integration)
   fixtures/ (synthetic y real, claramente identificados)
 contracts/ (maestro, plantilla y contratos individuales)
 docs/ (backlog, auditoría, referencias y evidencias DI/AC)
 data/ (entradas de ejecución; corridas locales en data/runs/; no versionar datos sensibles)
 artifacts/ (ignorado)
```

```mermaid
flowchart TD
 GUI[Desktop] --> IO
 GUI --> APP[Application]
 GUI --> PRE[Presentation]
 GUI --> ORD[Ordering]
 GUI --> DOM[Domain]
 IO --> DOM
 APP --> ORD
 APP --> DOM
 ORD --> DOM
 PRE --> DOM
 T[Core.Tests] --> IO
 T --> APP
 T --> PRE
 T --> ORD
 T --> DOM
```

Proyectos: Desktop → Core; Core.Tests → Core; Core no referencia Desktop ni tests. Namespaces `CEmestre.Core.Domain`, `.IO`, `.IO.Models`, `.Ordering`, `.Application`, `.Presentation`, `CEmestre.Desktop`, `.Controls`. IO solo Domain y BCL; Ordering/Presentation solo Domain y BCL; Application solo Domain y Ordering; Desktop consume Core. La separación interna de namespaces se revisa en PR: no está impuesta por ensamblados distintos. No agregar proyectos, interfaces, contenedores DI o servicios sin necesidad demostrada.

## 7. Frontera C — verificada en salida.json

Versión soportada inicialmente: `3.0` (string); no aceptar 1.0 por compatibilidad implícita. Proyección de campos requeridos (ejemplo real CE1101 G1, no catálogo completo):
```json
{"schemaVersion":"3.0","cursos":[{"codigo":"CE1101","nombre":"introducción a la programación","creditos":3,"carrera":"computadores","area":"computadores","grupos":[{"numero":1,"horarios":[{"dia":"JUE","inicio":"07:30","fin":"09:20"},{"dia":"MAR","inicio":"07:30","fin":"09:20"}]}]}]}
```
Raíz real incluye plan IC; no se necesita en el modelo. Campos no requeridos (`plan`, `semestre`, `requisitos`, `correquisitos`, `correquisitosPendientes`, `tieneChoque`, `choques`, `puedeMatricular`) se ignoran. Campos obligatorios: tipos exactos, arrays no nulos; código/nombre/carrera/área no blancos, créditos entero no negativo, grupo entero positivo, días LUN/MAR/MIE/JUE/VIE/SAB, `HH:mm` invariante, sin 24:00 por ahora. Comparación textual ordinal exacta (no cambiar caso ni trim). Rechazar claves ambiguas; grupo sin bloques permitido solo si no seleccionado. No descartar sesiones ni normalizar datos silenciosamente.

Comprobación Python de planificación, repetida durante la consolidación: 61 cursos, 366 claves curso/grupo únicas, 537 sesiones, 16 cursos de cero créditos, intervalo observado 00:30–21:50, mínimo 110 minutos. Nombre más largo observado: CS1502, «introducción a la técnica ciencia y tecnología» (46 caracteres). Las horas son datos, no límites arbitrarios para el futuro; renderizar madrugada y sábado. Catálogo 3.0 no prueba compatibilidad con cualquier catálogo futuro.

## 8. Frontera Prolog — provisional

Productor aún en desarrollo paralelo. `ContratoMaestroProlog.md` §§47–51 prevé `evaluacion_combinaciones.json`, versión `1.0`. `ContratoKANE3-40.md` documenta resultados internos, no certifica serialización final. El siguiente ejemplo sintético sigue la previsión (no es política real):
```json
{"schemaVersion":"1.0","combinaciones":[{"selecciones":[{"curso":"CE1101","grupo":1,"creditos":3,"carrera":"computadores","area":"computadores"}],"creditosTotales":3,"cumple":false,"razon":{"codigo":"BALANCE_CARRERA","carrera":"computadores"}},{"selecciones":[],"creditosTotales":0,"cumple":true,"razon":null}]}
```

| Campo | Contrato provisional |
|---|---|
| combinaciones | array; vacío válido |
| selecciones | array; vacío válido; curso, grupo, créditos, carrera y área obligatorios |
| creditosTotales | int >=0; preservar; verificar suma con aritmética segura, sin cambiar dato ni política |
| cumple | booleano explícito (no valor por defecto) |
| razon | presente, null explícito si cumple; objeto si rechaza |
| razon.codigo | BALANCE_CARRERA / LIMITE_AREA / INCOMPATIBILIDAD |
| payload | carrera / área / cursoA y cursoB, respectivamente (strings no blancos) |

Mantener N resultados y su orden, incluso rechazados o registros idénticos. No deducir `cumple`, no validar la regla de rechazo ni su prioridad, no interpretar salida Racket como Prolog. Campo desconocido adicional se ignora si no altera el contrato; código de razón desconocido o versión no soportada produce error. Distinguir campo ausente y null. La suma de créditos es una comprobación estructural propuesta, no un límite de matrícula. Si productor real diverge, revisar con él antes de adaptar: no exigirle cambiar por simple preferencia de C#. Si cambian campos obligatorios, roles o identidad, actualizar contrato, fixtures y consumidores. E4-00 libera diseño provisional; E4-11 exige salida real, revisión y regresión.

## 9. Domain — API e invariantes

Todas las clases concretas `public sealed`, propiedades get-only; constructores validan estructura y copian colecciones a wrappers de solo lectura (`Array.AsReadOnly(input.ToArray())` tras comprobaciones); sin elementos null. Los constructores aceptan `IReadOnlyList<T>` y los retornos de colecciones son `IReadOnlyList<T>`. No tipos JSON, WinForms, archivos ni reglas académicas.

| Tipo | Propiedades públicas (tipos) | Constructor público propuesto |
|---|---|---|
| WeekDay (enum) | Monday=0, Tuesday, Wednesday, Thursday, Friday, Saturday | — |
| ScheduleBlock | Day:WeekDay; StartMinute:int; EndMinute:int; DurationMinutes:int derivado | `(WeekDay day, int startMinute, int endMinute)` |
| CourseGroup | Number:int; Blocks:IReadOnlyList<ScheduleBlock> | `(int number, IReadOnlyList<ScheduleBlock> blocks)` |
| Course | Code, Name, Career, Area:string; Credits:int; Groups:IReadOnlyList<CourseGroup> | `(string code, string name, int credits, string career, string area, IReadOnlyList<CourseGroup> groups)` |
| CourseSelection | Course:Course; Group:CourseGroup; Credits:int, Career/Area:string derivados | `(Course course, CourseGroup group)` |
| RejectionKind (enum) | CareerBalance, AreaLimit, Incompatibility | — |
| RejectionReason | Kind:RejectionKind; Career, Area, CourseA, CourseB:string? | privado; métodos estáticos abajo |
| Combination | Ordinal:int; Selections:IReadOnlyList<CourseSelection>; TotalCredits:int; IsAccepted:bool; Reason:RejectionReason? | `(int ordinal, IReadOnlyList<CourseSelection> selections, int totalCredits, bool isAccepted, RejectionReason? reason)` |
| CombinationDataset | Combinations:IReadOnlyList<Combination> | `(IReadOnlyList<Combination> combinations)` |

RejectionReason: `public static RejectionReason ForCareerBalance(string career)`, `ForAreaLimit(string area)`, `ForIncompatibility(string courseA, string courseB)`; solo payload correspondiente no nulo; resto null. No se cuenta como patrón Factory adicional.

Invariantes:
- Day debe ser miembro definido del enum; `0 <= StartMinute < EndMinute < 1440`, intervalo [inicio, fin). No cruza medianoche; conservar cada sesión, no redondear.
- Course no admite códigos/nombres/carrera/área blancos, créditos negativos ni números de grupo repetidos. Group.Number positivo; colección vacía permitida para grupos no seleccionados. CourseSelection exige la misma instancia de grupo contenida en Course.Groups (no basta número) y al menos una sesión. CourseSelection deriva metadatos del catálogo después de igualdad exacta en Adapter.
- Combination: ordinal positivo, total no negativo, razón nula si y solo si aceptada. La comprobación de suma pertenece al lector; no modificar total. Vacía estructuralmente válida. No rechazar por choques o calcular política. Dataset admite cero combinaciones, ordinales únicos; Adapter asigna 1..N según orden de archivo. Ordenar no cambia ordinal; recargar reinicia identidad. No colapsar registros iguales.
- Errores por argumentos de API: ArgumentNullException/ArgumentException/ArgumentOutOfRangeException según caso; IO traduce fallos estructurales de datos a DataLoadException contextual. No capturar errores de programación como si fueran rechazo académico.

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
```

No jerarquía artificial de cursos por carrera o resultados por estado: Strategy satisface variación real de comportamiento. E4-02 implementa estos modelos, contratos comunes, WeeklyBlock, excepción y sorter genérico, pero no los lectores/estrategias concretas/sesión/proyector.

## 10. IO — Adapter

```csharp
public interface ICombinationSource
{
    CombinationDataset Load(string catalogPath, string evaluationPath);
}
// JsonFilesCombinationAdapter: clase public sealed que implementa ICombinationSource.
// Fragmento de contrato, no implementación completa.
```

Adapter implementa `Load` público; constructor público sin parámetros (crea lectores internos, no abre archivos hasta Load). `CatalogJsonReader` y `EvaluationJsonReader` internal sealed; `internal IReadOnlyList<Course> Read(string path)` y `internal IReadOnlyList<EvaluationRow> Read(string path)`, respectivamente. Usar System.Text.Json, comprobar explícitamente presencia/tipos/versión (p. ej. JsonDocument, lectura local y descarte al terminar); no depender de defaults de deserialización. Modelos `IO.Models.SelectionRow` y `EvaluationRow` internal, propiedades get-only: SelectionRow(CourseCode:string, GroupNumber:int, Credits:int, Career:string, Area:string); EvaluationRow(Selections:IReadOnlyList<SelectionRow>, TotalCredits:int, IsAccepted:bool, Reason:RejectionReason?). Constructors internos en mismo orden y tipos; reader conserva orden y valida estructura. Tests de lectores mediante InternalsVisibleTo("CEmestre.Core.Tests"); no hacerlos públicos solo para pruebas.

Algoritmo de Load:
1. Leer C y validar códigos/grupos únicos, intervalos y estructura; no comprobar reglas académicas.
2. Adapter construye **único** índice `Dictionary<(string CourseCode,int GroupNumber),(Course Course,CourseGroup Group)>` con igualdad ordinal de string y entero. Reader no construye otro índice persistente (HashSet local para detectar duplicados sí es válido).
3. Leer Prolog, validar campos y razones, total por suma segura; preservar datos. Para cada selección buscar clave en índice; verificar igualdad exacta de créditos, carrera y área y existencia de bloques. Ante referencia ausente/ambigua abortar.
4. Crear CourseSelection reutilizando referencias inmutables; Combination con ordinal 1..N y resultado original; devolver dataset solo al terminar todas. Coste promedio del índice O(G + S), sin contar lectura de archivos y construcción de bloques, G grupos y S selecciones. No recorrer catálogo por selección ni copiar curso por combinación.

```mermaid
classDiagram
 class ICombinationSource {
  <<interface>>
  +Load(catalogPath, evaluationPath) CombinationDataset
 }
 ICombinationSource <|.. JsonFilesCombinationAdapter
 JsonFilesCombinationAdapter --> CatalogJsonReader
 JsonFilesCombinationAdapter --> EvaluationJsonReader
 JsonFilesCombinationAdapter ..> CombinationDataset
 CatalogJsonReader ..> Course
 EvaluationJsonReader ..> EvaluationRow
 EvaluationRow --> SelectionRow
```

Target: ICombinationSource. Adapter: JsonFilesCombinationAdapter. Adaptees: representaciones externas JSON y lectores correspondientes. Cliente: MainForm (contra interfaz); Program solo compone. Demostrar transformación real entre claves, horarios y resultado de ambas fuentes, no etiquetar un parser como patrón sin adaptación.

### Errores de carga
`public sealed class DataLoadException : Exception` (IO); `Code:string`, `FilePath:string` de lectura; constructor público `(string code, string filePath, string message, Exception? innerException = null)`; mensaje contextual con índice/ordinal, curso/grupo o ruta JSON cuando proceda. No exponer stack trace al estudiante.

| Código | Uso |
|---|---|
| E4_INPUT_IO | archivo inexistente, acceso/lectura fallida |
| E4_JSON_SYNTAX | JSON mal formado o truncado |
| E4_SCHEMA | versión, campo/tipo, razón desconocida/contradictoria, total incoherente |
| E4_REFERENCE | código/grupo duplicado, referencia ausente, metadatos distintos |
| E4_SCHEDULE | día/hora/intervalo inválido, grupo seleccionado sin bloques |

Todo o nada: sin retorno parcial; la vista limpia sesión anterior si falla una carga solicitada. No convertir errores técnicos en rechazo académico ni dataset vacío. Cancelar un diálogo no inicia carga ni altera sesión.

## 11. Ordering — Strategy

```csharp
public interface IOrderingCriterion
{
    string Id { get; }
    string Label { get; }
    decimal? Score(Combination combination);
}
// CombinationSorter: public static class
// public static IReadOnlyList<Combination> Sort(IReadOnlyList<Combination> source, IOrderingCriterion criterion)
```

| Clase | Id | Label | Score (menor es mejor) |
|---|---|---|---|
| FewerDaysCriterion | days | Menos días | cardinalidad de días ocupados |
| FewerGapsCriterion | gaps | Menos huecos | suma de minutos libres entre sesiones del mismo día |
| EarlierAverageStartCriterion | average-start | Inicio promedio más temprano | promedio decimal de primera hora por día ocupado |
| ShorterLongestDayCriterion | longest-day | Menor jornada máxima | máximo de último fin menos primer inicio por día |

Cuatro implementaciones public sealed, constructor sin parámetros, sin estado mutable. Todas recorren sesiones de los grupos seleccionados; no usan resultado académico. Vacía: días=0, huecos=0, promedio=null, jornada=0. Sorter ordena por (es vacía, score es null, score ascendente, ordinal ascendente); siempre vacías al final y empates ordinal. Calcular score una vez por elemento; devolver nueva colección de solo lectura. No filtrar ni mutar; Strategy desconocida pero válida debe funcionar sin switch. El sorter genérico pertenece a E4-02, criterios concretos E4-06. Una estrategia de prueba demuestra polimorfismo y orden básico antes de integrar las cuatro reales.

Huecos: agrupar por día, ordenar por inicio y fin; inicializar finOcupado al fin del primer bloque. Para cada bloque siguiente sumar `max(0, inicio - finOcupado)`, actualizar `finOcupado=max(finOcupado,fin)`. No contar antes de primera ni después de última, ni entre días. Intervalos contiguos dan 0; 10 minutos cuentan. Intervalos superpuestos no producen huecos negativos ni evaluación de choque. Promedio: sumar mínimos de cada día ocupado y dividir en decimal por número de días; no redondear para ordenar. Jornada: max diario de (max fin - min inicio), incluye huecos. Días distintos contados una vez.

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
 ExplorerSession ..> CombinationSorter
```

Ejemplos sintéticos para unitarias (construir bloques concretos consistentes): A: lunes 09–10 y 12–13, martes 09–10; B: lunes 09–11; C: lunes 07–08, martes 08–09, miércoles 08–09; D: vacío. A:2/120/540/240, B:1/0/540/120, C:3/0/460/60, D:0/0/null/0 (días/huecos/inicio/jornada). Ordinales A=1,B=2,C=3,D=4. Órdenes: días B A C D; huecos B C A D; inicio C A B D; jornada C B A D.

## 12. Application — ExplorerSession

`public sealed class ExplorerSession`; constructor `(IOrderingCriterion initialCriterion)`; propiedades `CombinationDataset? Dataset`, `IOrderingCriterion CurrentCriterion`, `IReadOnlyList<Combination> OrderedCombinations`, `Combination? SelectedCombination`, todas lectura pública. Operaciones públicas void:
- `Replace(CombinationDataset dataset)`: ordenar con criterio actual, sustituir datos y seleccionar primero o null. No conservar ordinal entre datasets.
- `Clear()`: dataset null, lista vacía, selección null; conservar criterio.
- `ChangeCriterion(IOrderingCriterion criterion)`: reordenar dataset original conservando selección por ordinal; si sin datos solo cambia criterio.
- `Select(int ordinal)`: seleccionar por identidad, no reordenar; ordinal ausente provoca ArgumentException. No operar con null de forma implícita.

Sin setters públicos, estados coherentes al terminar, calcular resultados antes de sustituir estado. No conoce IO, WinForms ni Presentation. Orden y selección pertenecen a sesión, no al grid. Sin Observer adicional: refresco explícito suficiente para equipo de tres.

## 13. Presentation — proyección y razones

`public sealed class WeeklyBlock` con propiedades get-only `Day:WeekDay`, `StartMinute:int`, `EndMinute:int`, `CourseCode:string`, `CourseName:string`, `GroupNumber:int`; constructor público en ese orden (`WeekDay,int,int,string,string,int`), invariantes de intervalo/identidad equivalentes a Domain. Sin coordenadas ni colores. E4-02 entrega este modelo compartido.

`public static class WeeklyScheduleProjector`: `public static IReadOnlyList<WeeklyBlock> Project(Combination combination)`. Un bloque por sesión de cada grupo seleccionado; conserva texto, día y minutos; orden por día/inicio/fin y orden de origen si empate; vacío devuelve colección vacía; misma lógica para válida/rechazada. E4-07 implementa.

`public static class ReasonFormatter`: `public static string Format(RejectionReason reason)`. E4-08 implementa. Mensajes en español: «No cumple el balance de la carrera {career}.», «No cumple el límite del área {area}.», «Cursos incompatibles: {courseA} y {courseB}.». No inventar límites, porcentajes, datos académicos. Accepted muestra Válida y sin motivo; no llamar Format con null. Presentation no conoce sesión ni IO.

## 14. Desktop — diseño y mantenimiento

Una ventana MainForm y un UserControl semanal independiente. Community Designer: contenedores estáticos (TableLayoutPanel/SplitContainer según convenga, Dock/Anchor), campos de rutas, botones Examinar/Cargar, OpenFileDialog, ComboBox de criterios, DataGridView de solo lectura con ordinal, créditos, estado y razón, panel detalle, StatusStrip, contenedor del control semanal. Código manual: eventos, binding/actualización, carga, selección y layout dinámico. No clase por botón, no formulario por combinación. Código/razón completos accesibles; no depender solo de color.

`MainForm()` ejecuta InitializeComponent y configura únicamente estado visual seguro para diseñador. `MainForm(ICombinationSource source, ExplorerSession session, IReadOnlyList<IOrderingCriterion> criteria)` encadena al anterior y configura dependencias una vez. Validar no nulos y lista de criterios no vacía, IDs únicos, criterio inicial perteneciente a lista. No cargar datos desde diseñador/constructor sin petición. `Program.cs` usa inicialización WinForms y compone Adapter, las cuatro estrategias (days primero), ExplorerSession y MainForm. Evitar colisión namespace Application con `System.Windows.Forms.Application.Run` usando nombre completo o alias. No contenedor DI.

MainForm privados previstos: LoadData, RefreshView, RefreshSelectionDetails, SetLoadingState. Registrar eventos una sola vez; durante refresh usar guardia privada y try/finally para evitar SelectionChanged recursivo. Desactivar sort nativo por encabezados; restaurar selección mediante ordinal asociado a fila, nunca row index. Al elegir criterio invocar sesión y actualizar lista/detalle; al elegir fila seleccionar sin ordenar y proyectar; al cargar invocar fuente y Replace; al fallar Clear, limpiar y mostrar error; no abrir JSON ni calcular reglas en GUI. Cambiar rutas sin cargar marca entradas pendientes, no atribuir dataset previo a nuevas rutas. Cancelación de diálogo no modifica estado.

```mermaid
stateDiagram-v2
 [*] --> SinDatos
 SinDatos --> Cargando: Cargar
 Disponible --> Cargando: Recargar
 Vacio --> Cargando: Recargar
 Error --> Cargando: Reintentar
 Cargando --> Disponible: dataset no vacío
 Cargando --> Vacio: dataset vacío
 Cargando --> Error: fallo / Clear
 Disponible --> Disponible: criterio o selección
```

Combinación sin cursos: fila seleccionada, horario vacío y texto específico. Todas rechazadas: lista normal y seleccionable. Error y sin resultados son estados diferentes. Durante carga impedir acciones concurrentes; medir antes de introducir asincronía; si se necesita, UI se actualiza en su hilo y no acepta resultados obsoletos.

### 14.1 WeeklyScheduleControl
`public partial class WeeklyScheduleControl : UserControl`, constructor público sin parámetros e `InitializeComponent`, `public void ShowSchedule(IReadOnlyList<WeeklyBlock> blocks)`. Solo consume bloques; no conoce JSON, sesión, criterios ni política. Designer establece panel con AutoScroll, contenedor y componentes estáticos. Manual crea ejes, seis columnas LUN–SAB y labels dinámicos. Rango temporal adaptable a min inicio/max fin; para vacío referencia visual 07:00–18:00, no restricción de datos. `Y=(inicio-base)*escala`, altura por diferencia de extremos convertidos a píxeles, sin redondear horas de entrada. Ancho/escala/scroll suficiente para código, nombre completo y grupo dentro del bloque en condiciones normales. Ofrecer detalle accesible como respaldo, no reemplazo habitual. Evitar altura mínima que falsee duración. Al cambiar, retirar y disponer solo controles dinámicos anteriores; conservar estáticos. Resize y scroll deben seguir permitiendo acceso. Intervalos superpuestos: no ocultar información ni marcar rechazo; representar lateralmente si hace falta o alternativa verificable que conserve todos los bloques. No implementar detector académico. Labels son hipótesis inicial; evaluar dibujo personalizado solo si no satisfacen prueba.

**Prueba gráfica diferida a E4-07 (decisión del usuario):** integrar y probar de dos en dos: (1) Panel AutoScroll + Label, (2) código/nombre largo/grupo + scroll horizontal/vertical, (3) resize + reapertura del Designer y build CLI, (4) generación dinámica + posición/duración exacta, (5) madrugada/sábado + limpieza/reconstrucción. Incluir datos de múltiples sesiones y superposición sintética; registrar pasos, resultado, versión y capturas. No se declara verificada antes de ejecutar. No volver a construir prototipo descartable fuera del repo salvo necesidad justificada.

### 14.2 Política de propiedad de archivos
Designer genera `.Designer.cs` y `.resx`; versionarlos si forman parte de solución. No editar generados manualmente como práctica normal ni introducir lógica de negocio en InitializeComponent. Un propietario activo por formulario/control durante cambios. E4-08B y E4-09 mantienen mismo dueño de MainForm. E4-07B posee WeeklyScheduleControl. E4-08B puede maquetar antes de terminar API de sesión, no crear duplicados de clases. Los cambios de interfaces se coordinan antes de editar. No editar simultáneamente el mismo archivo desde ambos IDE.

| Defecto | Revisar primero |
|---|---|
| Layout/resize | Designer, Dock/Anchor y control semanal |
| Eventos duplicados | MainForm, suscripciones y guardia |
| JSON | lectores |
| Curso/grupo erróneo | Adapter y fuentes |
| Orden | Strategy/sorter |
| Selección perdida | ExplorerSession y binding |
| Razón | reader si dato erróneo, formatter si texto |
| Bloques incorrectos | Projector; coordenadas en WeeklyScheduleControl |

## 15. Pruebas, fixtures y validación

Proyecto MSTest único; unitarias y regresión automatizadas de Core, pruebas manuales reproducibles de GUI, integración real separada. Tests por módulo y `Integration/`; acceso a internals solo para pruebas. Fixtures copiados/rutas resueltas desde test output o relativa documentada (no rutas de usuario). No mocking framework requerido.

| Grupo | Mínimos obligatorios |
|---|---|
| Domain | cero créditos; negativos; enum inválido; hora 0/1439, invertida/igual/fuera de rango; sábado/madrugada; varios bloques; grupo ajeno mismo número; grupo vacío seleccionado; duplicados; null en colecciones; copias defensivas; razón incoherente/incompleta; combinación y dataset vacíos; ordinal duplicado |
| Catalog | JSON 3.0 real, campos ignorados, UTF-8, horas exactas, duplicados, versión/tipo/ausente, archivos inaccesibles |
| Evaluation | tres razones, accepted null explícito, rechazo sin razón, campo faltante vs null, código desconocido, Racket no evaluado, vacíos, total incongruente, JSON truncado |
| Adapter | clave compuesta, grupo ausente, metadatos exactos (incluido caso), referencias compartidas, orden/cardinalidad, fallo en última fila no retorna parcial |
| Sorter y Strategy | A–D, empate, score null, no mutación, 10 min, adyacencia, huecos entre días excluidos, intervalos contenidos, cuatro criterios, conservación de aceptadas/rechazadas |
| Session | carga inicial, cambiar criterio y conservar ordinal, seleccionar rechazada, inválido, recargar/reset, Clear conserva criterio, dataset vacío |
| Presentation | un bloque por sesión, horas y texto exactos, orden determinista, vacíos, razones sin inventar |
| GUI | prueba diferida §14.1, lista/razón/selector, cancelación, errores y reintento, cambio y recarga, todas rechazadas, vacío, no doble evento |
| Integración real | dos corridas con parámetros distintos, cardinalidad y ejemplos contra originales, publicación y ejecución fuera de fuente en equipo defensa |

### 15.1 Oráculo sintético disponible
Archivo `tests/fixtures/synthetic/evaluacion_prolog_fixture_provisional.json`: cinco resultados sintéticos, siete selecciones, unión 7/7 con catálogo 3.0 y metadatos iguales; total coincide. Veredictos ficticios; no validar políticas con este archivo. Comprobación Python independiente de planificación 26-nov (no MSTest):

| Ordinal | Días | Huecos min | Inicio min | Jornada máxima min | Bloques |
|---|---:|---:|---:|---:|---:|
| 1 | 2 | 800 | 450 | 620 | 4 |
| 2 | 2 | 0 | 450 | 110 | 2 |
| 3 | 2 | 20 | 450 | 230 | 4 |
| 4 | 4 | 0 | 705 | 110 | 4 |
| 5 | 0 | 0 | null | 0 | 0 |

Órdenes: días 1,2,3,4,5; huecos 2,4,3,1,5; inicio 1,2,3,4,5; jornada 2,4,3,1,5. Estos resultados son oráculo, no evidencia de código C# implementado. Agregar A–D porque este fixture no distingue los cuatro órdenes entre sí.

## 16. Integración y calidad

Flujo defensa: C → Racket → Prolog → C# con catálogo de misma corrida. Comandos exactos de productores pendientes de confirmar con sus README vigentes; no inventar. Verificar exportación real de Prolog (versión, claves, tipos, razones, total, metadatos, cardinalidad) antes de cerrar E4-11; si difiere revisar frontera. Repetir con parámetros distintos; guardar logs, exit codes, archivos y recuentos. Comparar bloques de muestra con catálogo y resultados con Prolog, no reevaluar política en C#. Medir tamaño, tiempos y memoria de cargas representativas (sin umbrales arbitrarios por ahora). Si no cabe en memoria o UI se bloquea significativamente, evaluar optimización/paginación/asincronía con evidencia y sin perder registros. No introducirlas anticipadamente.

Build/test Release en clon limpio; publicar y probar carpeta completa en Windows de defensa. Cada integrante conoce todas las partes, no solo su historia; ensayo de modificación y ejecución real. README: instalación, SDK, estructura, comandos verificados, formatos y procedencia, errores, fórmulas, diagramas, tests, publicación y limitaciones. Integración de código con revisión cruzada y commits significativos; rama/remoto acordados en E4-01, sin merge main hasta autorización del equipo.

## 17. Definition of Done y entregables académicos

Cada historia: criterios verificables cumplidos, contrato vigente respetado, dependencia permitida, build/test y regresión aplicables verdes, revisión por otro miembro, commits significativos, contrato individual actualizado con pruebas/evidencias y cambios reales, integración en rama acordada. UI requiere prueba manual además de build. Habilitadores y documentos usan evidencias aplicables; no inventar tests de código en tareas puramente documentales. Done de toda etapa: todos los requisitos obligatorios con evidencia real, integración de cuatro etapas, defensa reproducible, documentación y Git correctos, PDF DI y AC entregados separados.

DI: requisitos, dos alternativas viables cada una con diagrama, valoración objetiva de criterios técnicos/recursos/social/cultural/ambiental y factores del enunciado pertinentes, selección justificada, diseño final (bloques, UML, flujos/estados, algoritmos y patrones), checklist validado. AC: necesidades reales de aprendizaje, tecnologías emergentes relevantes con fuentes, acciones con evidencia y evaluación cuantitativa crítica (pre/post o comparación equivalente), sin inventar métricas. Ambos se trabajan desde inicio, no después de terminar C#. Fecha 2-dic a las 08:00.

## 18. Pendientes y control de cambios

| Pendiente | Responsable funcional | Gate |
|---|---|---|
| Exportación definitiva Prolog, comandos, políticas y estado final | productor etapa 3 + responsable E4-04/11 | antes de integración E4-11 |
| Catálogo y resultados de misma corrida, nueva corrida si cambia parámetros | equipo integración | E4-11 |
| SDK/compilación en restantes equipos y defensa | cada integrante, E4-01/11 | antes de cerrar respectivas historias |
| Prueba gráfica labels, textos, resize, extremos y solapamiento visual | E4-07B | E4-07 |
| Capacidad y rendimiento reales | E4-11, ajustar si medido | E4-11 |
| Identidades Git, nombres de rama/remoto, IDs reales de tablero | equipo | E4-01 |

Esta v1.1 consolida la línea base v1.0, que reemplazó las propuestas 0.1, 0.2 y enmienda 0.3 en lo relativo a decisiones de etapa 4. No certifica que Prolog esté terminado ni que existan clases implementadas. Los contratos C#/interfaces presentados son diseño; E4-02 los materializa y verifica. Las nuevas precisiones (error, IDs de estrategia, métodos de razón, constructores, total estructural, allowPrerelease false) quedan sujetas a cambio coordinado si el código o productor revelan una incompatibilidad. No se requieren más pruebas temporales ahora.

## 19. Fuentes revisadas

- `CESEMESTRE Etapa 4.pdf`, pp. 1–5: alcance, rúbrica, atributos, operación y autorización C#.
- `ContratoArquitecturaEtapa4.md` (0.1), `BacklogScrumEtapa4.md` preliminar, `RevisionArquitecturaEtapa4.md` preliminar, `RevisionEtapa4_v0.2.md`, `EnmiendaInterfazEtapa4_v0.3.md`.
- `salida.json` 3.0; `evaluacion_prolog_fixture_provisional.json`; `ContratoMaestroProlog.md` §§47–51; `ContratoKANE3-40.md`; `ContratoKANE3-34.md`. Las muestras históricas de Racket no son salida final Prolog.
- Evidencia de terminal y confirmación del usuario en la conversación: SDK, Designer, integración temporal, MSTest y publicación. Decisión 26-nov: equipo 3, cuatro criterios, Insiders, balance por complejidad, Prolog paralelo, diferir prueba gráfica.

## 20. Product Backlog integrado — Scrum

### 20.1. Product Goal y Sprint Goal

Entregar un explorador Windows Forms independiente que integre los resultados reales de C, Racket y Prolog, muestre todas las combinaciones y razones, permita ordenarlas con cuatro estrategias y visualice código, nombre, grupo y horas exactas. Sin reglas académicas duplicadas. El incremento debe ser reproducible, defendible y documentado.

Se prioriza el valor verificable de las historias y su dependencia técnica, no las horas de cada persona. Un Sprint corto es una propuesta de organización; no se inventan dedicaciones, velocidades, puntos ni capacidad. Los Developers acuerdan las asignaciones al crear tickets; todos implementan y revisan. Daily breve para bloqueos; Review con incremento real; retrospectiva con evidencia AC. Tablero: Backlog → Ready → In Progress → Review → Integration/Test → Done; bloqueo marcado con motivo. El plazo externo es 2-dic-2026 (PDF DI y AC a las 08:00; último commit el mismo día). Cierre interno sugerido 1-dic, no compromiso de capacidad.

### 20.2. Definition of Ready y Done

Ready: objetivo y criterios verificables; límites, API, archivos y dependencias acordados; fixture identificado; segmento desbloqueado. Una historia puede comenzar con datos sintéticos cuando su contrato lo permite. No se confunde compatibilidad provisional con real.

Done de implementación: criterios satisfechos; build, tests específicos y regresión verdes; revisión de otro integrante; cambios integrados en rama acordada; commits significativos; contrato individual documenta lo implementado, evidencia, limitaciones y divergencias. GUI requiere pruebas manuales reproducibles. Habilitadores y entregables documentales se verifican con sus propios criterios, no pruebas ficticias. Si falta un criterio de cierre, permanece abierta. Todo el producto requiere integración real, no solo fixtures.

### 20.3. Backlog ordenado y dependencias

P0 = habilitador crítico, requisito de entrega o integración; P1 = funcionalidad obligatoria de alto valor, no opcional. Las dependencias son de cierre salvo donde se permite iniciar maquetación/fixtures explícitamente. A/B/C son rutas propuestas, no nombres ni asignaciones reales.

| ID | Tipo | Elemento | Dependencias de cierre | Ruta | Prioridad |
|---|---|---|---|---|---|
| E4-00 | Habilitador | Contratos de frontera provisionales | — | A + equipo | P0 |
| E4-01 | Habilitador | Infraestructura y Git | — | C + equipo | P0 |
| E4-02 | Habilitador | Domain y API común | 00, 01 | B + revisión A/C | P0 |
| E4-03 | Habilitador | Lector C | 00, 02 | A | P1 |
| E4-04 | Habilitador | Lector Prolog | 00, 02 | B | P1 |
| E4-05 | HU | Adapter y modelo unificado | 03, 04 | A | P0 |
| E4-06 | HU | Strategy y ordenamiento | 02 | B | P1 |
| E4-07 | HU | Horario semanal | 02 | A (07A) + C (07B) | P1 |
| E4-08 | HU | Exploración y razones | 02, 06 (cierre) | B (08A) + C (08B) | P1 |
| E4-09 | HU | GUI integrada | 05, 06, 07, 08 | C + A/B | P0 |
| E4-10 | HU excluida | Observer adicional | N/A equipo 3 | — | N/A |
| E4-11 | Habilitador | Integración real y publicación | 00, 09 + productores reales | A + equipo | P0 |
| E4-12 | Entregable | DI | 11 (validación final) | A coordina, todos | P0 |
| E4-13 | Entregable | AC | — (evidencia real continua) | B coordina, todos | P0 |
| E4-14 | Habilitador | Cierre y defensa | 11, 12, 13 | C coordina, todos | P0 |

14 elementos activos; E4-10 se conserva para trazabilidad. E4-12 comienza desde el inicio aunque su cierre requiere evidencia de E4-11; AC comienza desde el inicio y termina con evaluación cuantitativa real. Las tareas pueden solaparse; las dependencias no son un calendario.

### 20.4. Historias y habilitadores detallados

#### E4-00 — Acordar contratos de datos y decisiones base
**Objetivo:** desbloquear a los consumidores sin esperar al exportador final de Prolog.  
**Dependencias:** ninguna. **Archivos:** maestro, fixture provisional, registro de decisiones; no código funcional.

**Criterios de aceptación:**
1. Catálogo 3.0 verificado; campos, clave curso/grupo, horas, metadatos y autoridad de cada fuente definidos en maestro §§3,7,8.
2. Contrato previsto Prolog 1.0 documentado con las tres razones y campos obligatorios, explícitamente provisional; fixture sintético identificado, coherente con catálogo. No se afirma que el productor lo haya exportado.
3. Cuatro criterios, desempate, vacío al final, equipo de tres y exclusión Observer registrados.
4. Dependencia externa de salida definitiva y comandos de productores asignada a seguimiento E4-04/11; verificar con responsables cuando esté disponible. Puede cerrarse la línea base provisional sin tener archivo real.
5. Decisiones revisadas y compartidas, control de cambios establecido. No inventar hash/ID de corrida ni obligar productor a adaptarse sin acuerdo.

#### E4-01 — Crear infraestructura C# reproducible
**Objetivo:** solución compilable común y repo independiente.  
**Dependencias:** ninguna. **Archivos:** `.sln`, `global.json`, `.csproj`, `.gitignore`, README, Program/MainForm iniciales, smoke test. Entregar ownership de MainForm a E4-08B tras integración.

**Criterios:**
1. SDK referencia 10.0.404, latestPatch, .NET 10; Core/Tests net10.0, Desktop net10.0-windows, WinForms. Referencias Desktop→Core, Tests→Core exclusivamente.
2. En repo real, `dotnet restore`, `dotnet build`, `dotnet test` exitosos y ventana inicial ejecutable; no reutilizar logs temporales como evidencia final.
3. Designer Community y VS Code operables sobre la misma solución; README reproducible; archivos generados relevantes versionados, bin/obj/.vs/artifacts excluidos.
4. Repo independiente, remoto y rama de integración acordados; no asumir nombre ni merge a main. Los tres pueden clonar, compilar y probar (equipo defensa confirmado en 11).
5. Evidencia de smoke test y commit inicial; si un equipo falta por verificar, no cerrar ese criterio aunque la base permita iniciar 02 en rama común.

#### E4-02 — Modelar dominio y API común
**Objetivo:** liberar contratos compartidos para trabajo paralelo.  
**Dependencias:** 00, 01 (puede iniciar una vez disponible la base compilable). **Archivos:** Domain, IO/ICombinationSource, IO/DataLoadException, Ordering/IOrderingCriterion y CombinationSorter, Presentation/WeeklyBlock, acceso internals para tests y tests propios.

**Criterios:**
1. Siete clases, dos enums, propiedades y constructores según maestro §9; grupos por pertenencia real, ordinal positivo y único, razón coherente, créditos cero permitidos y objetos inmutables con copias defensivas.
2. ICombinationSource, IOrderingCriterion, DataLoadException y WeeklyBlock materializados con firmas acordadas; firmas de sesión, proyector, formatter y control semanal documentadas, sin duplicar sus implementaciones.
3. Sorter genérico aplica score una vez por elemento, orden ascendente, null después de números, vacías al final y empate por ordinal; no modifica entrada. Estrategia de prueba demuestra sustitución sin switch.
4. Tests de invariantes, pertenencia, nulos, colecciones, días/intervalos y sorter; ninguna dependencia de Domain hacia otros módulos. UML/contrato individual actualizado.
5. No implementar lectores, estrategias concretas, sesión, proyector, formatter o GUI en esta historia. Revisar API con A/C antes de cambios posteriores.

#### E4-03 — Leer catálogo de C
**Objetivo:** obtener objetos Course con grupos y sesiones exactas.  
**Dependencias:** 00, 02. **Archivos:** IO/CatalogJsonReader y tests IO/catálogo.

**Criterios:**
1. Reader internal, `Read(string path): IReadOnlyList<Course>`; lee UTF-8, versión 3.0, campos requeridos y tipos exactos. Conserva códigos, nombres, créditos, carrera, área, grupos y bloques.
2. Días LUN–SAB y HH:mm a minutos; conserva madrugada, sábado, múltiples sesiones y cero créditos. No modifica nombres/caso ni interpreta requisitos o choques.
3. Rechaza curso duplicado, grupos duplicados por curso, versión/tipo/campo inválido, horas fuera del contrato, JSON mal formado y archivo inaccesible con códigos DataLoadException de maestro §10.
4. Devuelve colección de cursos; **no crea índice de unión persistente**, que pertenece a 05. HashSet local de unicidad permitido.
5. Tests con catálogo real y fixtures negativos; contrato individual con firma, evidencia y errores. No lee Prolog.

#### E4-04 — Leer evaluaciones de Prolog
**Objetivo:** conservar resultados de política ya evaluados, sin ejecutar reglas.  
**Dependencias:** 00, 02. **Archivos:** IO/EvaluationJsonReader, IO/Models/SelectionRow y EvaluationRow, tests/fixtures de evaluación.

**Criterios:**
1. Reader internal `Read(string path): IReadOnlyList<EvaluationRow>` según esquema provisional 1.0. Preserva orden, cantidad, selecciones, créditos totales, estado y payload de razón. Distingue campo ausente de null.
2. Aceptada con null; rechazada con razón válida; tres códigos previstos; rechaza razón desconocida, estado contradictorio, versión/tipo incorrecto, salida Racket sin evaluación, archivo inaccesible o JSON truncado.
3. Verifica suma segura de créditos como integridad, sin sustituir total ni evaluar límites; vacíos válidos. Errores clasificados conforme al maestro.
4. Tests para todas las razones, aceptadas, vacíos, datos incompletos y metadatos exactos; no conoce catálogo ni GUI.
5. Puede cerrar contra contrato provisional con evidencia sintética y limitación explícita. Cuando productor exporte, revisar compatibilidad y ajustar/reabrir si cambia; E4-11 no cierra hasta evidencia real.

#### E4-05 — Integrar catálogo y evaluaciones (Adapter)
**HU:** Como estudiante, quiero cargar los resultados y sus cursos/grupos para explorar los horarios completos sin perder la evaluación académica.  
**Dependencias:** 03, 04. **Archivos:** IO/JsonFilesCombinationAdapter, tests Integration/Adapter.

**Criterios:**
1. Implementa ICombinationSource.Load; adapta ambas representaciones externas al dominio sin exponer JSON ni modelos internos al cliente.
2. Construye una vez índice de clave compuesta (código exacto, número); reutiliza referencias Course/CourseGroup; compara créditos, carrera y área exactamente; no mezcla corridas deliberadamente.
3. Preserva N registros, orden original, selecciones, total, resultado y razón, incluso duplicados idénticos. Ordinal 1..N por carga.
4. Referencia ausente/ambigua, metadatos diferentes o grupo seleccionado sin bloques abortan sin dataset parcial, con error contextual. No se transforma en rechazo académico.
5. Tests de fixture compatible 7/7, cardinalidad, referencias compartidas, vacíos, grupo mismo número distinto curso, fallo en última combinación y errores; cliente contra interfaz y UML Adapter. No GUI ni ordenamiento.

#### E4-06 — Ordenar por criterios intercambiables (Strategy)
**HU:** Como estudiante, quiero cambiar el criterio de ordenamiento para comparar los horarios según mis preferencias.  
**Dependencias:** 02. **Archivos:** cuatro clases concretas Ordering, tests de estrategias. Sorter pertenece a 02; corregirlo solo con coordinación.

**Criterios:**
1. Cuatro implementaciones IOrderingCriterion: FewerDaysCriterion, FewerGapsCriterion, EarlierAverageStartCriterion, ShorterLongestDayCriterion; IDs y labels de maestro §11.
2. Menos días distintos; huecos en minutos entre intervalos del mismo día con máximo fin ocupado; promedio decimal de primera clase por día; máxima jornada de cualquier día (incluye huecos). No contar noches, no evaluar choques.
3. Sorter común aplica las cuatro, preservando todo estado y razón, con empates y vacíos según contrato. Nueva estrategia de prueba funciona sin modificar sorter.
4. Tests A–D con órdenes B A C D / B C A D / C A B D / C B A D; fixture provisional y casos 10 min, adyacencia, intervalos contenidos, sábado, vacío, null, no mutación.
5. Contrato, UML y demostración de polimorfismo con la interfaz.

#### E4-07 — Representar horario semanal
**HU:** Como estudiante, quiero ver las sesiones de la combinación seleccionada ubicadas en una semana para saber a qué curso y grupo asistiría.  
**Dependencias:** 02. **Subtareas:** 07A proyector Core (ruta A); 07B control WinForms (ruta C). 07B puede usar WeeklyBlock sintético desde 02. **Archivos:** Presentation/WeeklyScheduleProjector, tests de proyección; Desktop/Controls/WeeklyScheduleControl y sus generados. No editar MainForm.

**Criterios:**
1. Project produce un WeeklyBlock por sesión, con día, inicio, fin, código, nombre y grupo exactos; orden estable por día/inicio/fin, vacío sin bloques; funciona también con rechazadas.
2. Control recibe solo IReadOnlyList<WeeklyBlock>; seis columnas, eje temporal adaptable, posición y altura por minutos reales; muestra código, **nombre completo y número de grupo dentro del bloque**. Scroll/escala permiten lectura; detalle es apoyo, no sustituto habitual.
3. Prueba diferida acordada, integrar y probar de dos en dos: Panel AutoScroll + Label; texto largo + scroll; resize + Designer/CLI; generación dinámica + posiciones; madrugada/sábado + limpieza/reconstrucción. Registrar evidencia real y fallos, no solo capturas estáticas.
4. No se pierden sesiones al cambiar selección ni se acumulan controles; manejar superposición sintética sin ocultar datos ni recalcular choques, conservar duración real. No depender únicamente del color.
5. Unitarias de 07A y prueba manual reproducible de 07B con fixtures, incluida CS1502 y CE1101; evidencia y contrato individual. Cierra al verificar ambas subtareas.

#### E4-08 — Explorar combinaciones, selección y razones
**HU:** Como estudiante, quiero ver las combinaciones válidas y rechazadas con sus razones y mantener mi selección al cambiar el criterio para compararlas.  
**Dependencias:** 02 para iniciar; 06 para cerrar integración con estrategias concretas. **Subtareas:** 08A ExplorerSession + ReasonFormatter + tests (B); 08B lista, selector y detalles MainForm/Designer (C). Puede maquetar 08B con datos de prueba y terminar wiring cuando sesión esté lista. No introducir stub público duplicado.

**Criterios:**
1. ExplorerSession inicializa, Replace, Clear, ChangeCriterion y Select conforme maestro §12; selecciona primero del nuevo orden o null, conserva ordinal al reordenar y resetea al recargar.
2. Selección inválida error de API, aceptadas/rechazadas igualmente seleccionables, vacíos y sin datos diferenciados; cambios de criterio no mutan dataset.
3. ReasonFormatter conserva payload original y texto claro, no inventa reglas. Lista incluye ordinal, total, estado y razón; panel detalle disponible.
4. DataGridView solo lectura, desactivar sort de encabezados, seleccionar por ordinal, guardia de eventos; selector ofrece cuatro criterios, menos días por defecto. Demostrar con fixtures y criterios reales antes de cerrar.
5. Unitarias de sesión/formatter y prueba visual de lista; responsabilidades UI separadas de carga completa 09. No editar control semanal de 07. Un único propietario MainForm continúa en 09.

#### E4-09 — Integrar flujo de la GUI
**HU:** Como estudiante, quiero abrir ambos archivos, explorar las combinaciones y ver su horario en una sola aplicación para usar el resultado completo.  
**Dependencias:** 05, 06, 07, 08. **Archivos:** Program, MainForm/Designer (mismo propietario de 08B), tests de integración y evidencia manual.

**Criterios:**
1. Program compone Adapter, cuatro estrategias, sesión y formulario; constructores compatibles Designer, sin DI container ni carga en diseño. No lógica JSON/ordenamiento académico en GUI.
2. Examinar/cargar ambos archivos, manejar cancelación sin alterar sesión, entradas pendientes, deshabilitar interacción durante carga y reintentar después de error.
3. Carga válida conserva todas las combinaciones y razones; cambio de criterio mantiene identidad; cambio de fila actualiza detalle y horario exacto incluyendo rechazadas.
4. Distingue sin datos, cargando, dataset vacío, combinación vacía, todas rechazadas y error. Fallo limpia datos anteriores y muestra error contextual; prueba recarga, JSON inválido y referencias incompatibles.
5. Prueba reproducible de extremo a extremo con fixture, build Release y regresión. No declarar compatibilidad real con Prolog hasta 11; medir antes de introducir asincronía.

#### E4-10 — Observer (excluida)
El enunciado exige Observer adicional solo para equipos de cuatro. Somos tres; no se implementa ni cuenta como uno de los dos patrones. ID reservado para trazabilidad.

#### E4-11 — Integración real y publicación
**Objetivo:** demostrar funcionamiento de las cuatro etapas con datos de una misma corrida, más distribución reproducible.  
**Dependencias:** 00, 09 y exportación final real de Prolog. **Archivos:** README, evidencias, fixtures reales autorizados, scripts si necesarios; correcciones en módulos con sus propietarios.

**Criterios:**
1. Confirmar comandos/versiones de productores desde sus repositorios; ejecutar C→Racket→Prolog→C# con parámetros distintos en al menos dos corridas; conservar procedencia y logs. No sustituir con fixture.
2. Verificar versión/estructura real de Prolog frente al contrato, cardinalidad, metadatos, razones y bloques de muestra; probar válidas/rechazadas y recarga. Si no se consigue algún caso requerido, documentar y resolver, no declarar cubierto.
3. Medir cargas representativas (cantidad, tamaño, tiempo, memoria si disponible); corregir problemas demostrados sin agregar reglas ni perder resultados. No inventar umbrales ni mediciones.
4. Restore/build/test Release en clon limpio y publicación self-contained win-x64; ejecutar carpeta completa fuera del repo y en equipo de defensa. Comandos y exit codes registrados.
5. Documentar integración, divergencias y limitaciones en maestro/contrato. Si exportador cambia, actualizar 04/05, fixtures y regresión; defectos académicos se devuelven al productor.

#### E4-12 — Atributo Diseño (DI)
**Entregable:** PDF separado. **Inicio:** desde planificación; **cierre:** 11 + validación. A coordina, todos contribuyen.

**Criterios:** requisitos trazables; dos alternativas viables con diagrama cada una; comparación objetiva con criterios técnicos y factores pertinentes de recursos/costos, seguridad, sociales, culturales, ambientales/carbono (justificar pertinencia/no aplicabilidad, no inventar); selección razonada; diseño final con bloques, UML, flujos/estados, algoritmos y patrones; checklist de validación con evidencia real y limitaciones; PDF revisado y entregado antes del 2-dic 08:00. No confundir contrato de diseño con implementación comprobada.

#### E4-13 — Atributo Aprendizaje Continuo (AC)
**Entregable:** PDF separado. **Inicio:** inmediato; cierre con evidencia real de estrategias, sin dependencia de cierre de una historia específica. B coordina, todos contribuyen.

**Criterios:** necesidades reales de aprendizaje de la etapa; identificar tecnologías nuevas/emergentes y fuentes; acciones ejecutadas con evidencia (ejercicios, logs, commits, pruebas, etc.); evaluación cuantitativa crítica con método y datos comparables, antes/después o equivalente; reflexión sobre eficacia y limitaciones; revisión y entrega 2-dic antes de 08:00. Registrar integrante, necesidad, acción, métrica, valor inicial/final real, evidencia y conclusión; no inventar métricas ni atribuir aprendizaje ajeno.

#### E4-14 — Cierre técnico y defensa
**Objetivo:** entrega reproducible y dominio colectivo del código. **Dependencias:** 11, 12, 13. C coordina, todos participan.

**Criterios:**
1. Checklist requisitos y DoD de todos los elementos obligatorios, contratos individuales reales, riesgos y evidencia; sin fallos de compilación ni pendientes obligatorios ocultos.
2. Historial significativo de todos, Git limpio, revisión cruzada, rama acordada y regresión. Merge a main solo con autorización. Entregar enlace correcto y comprobar PDFs entregados por separado.
3. Ensayar ejecución con parámetros distintos, explicar objetos, Adapter, Strategy, sesión, proyección, GUI y tests; todos pueden modificar partes pequeñas sin romper contratos.
4. Review demuestra incremento real; retrospectiva registra aprendizajes y problemas. Verificar equipo de defensa y plazo; no afirmar que una defensa futura ya ocurrió.

### 20.5. Dependencias y trabajo paralelo

```mermaid
flowchart TD
 E00[E4-00] --> E02[E4-02]
 E01[E4-01] --> E02
 E02 --> E03[E4-03]
 E02 --> E04[E4-04]
 E02 --> E06[E4-06]
 E02 --> E07[E4-07 A/B]
 E02 --> E08[E4-08 A/B]
 E03 --> E05[E4-05]
 E04 --> E05
 E06 --> E08
 E05 --> E09[E4-09]
 E06 --> E09
 E07 --> E09
 E08 --> E09
 E00 --> E11[E4-11]
 E09 --> E11
 P[Prolog real y productores] --> E11
 E11 --> E12[E4-12 cierre DI]
 E11 --> E14[E4-14]
 E12 --> E14
 E13[E4-13 AC] --> E14
```

La flecha 06→08 se refiere al cierre, no impide iniciar 08A/B con estrategias de prueba. La flecha 11→12 tampoco impide documentar diseño desde inicio. Las dependencias de cierre de E4-01 no impiden preparar código sobre base compilable mientras los demás equipos se verifican; no cerrar 01 hasta cumplir sus criterios. Prolog real no es requisito de inicio de 04/05/09. Contratos de IO y Domain se revisan antes de consumidores.

#### Distribución equilibrada propuesta

| Ruta | Trabajo principal en orden orientativo | Revisión cruzada |
|---|---|---|
| A | 00; 03; 07A mientras 04 avance; 05 cuando ambos lectores estén listos; coordinar 11/DI | B revisa IO; C revisa proyección |
| B | 02; 04; 06; 08A; coordinar AC | A revisa Domain/Strategy; C revisa sesión |
| C | 01; 07B; 08B; 09; coordinar cierre | A/B revisan UI y eventos |

Balance por complejidad: se mueve lector de Prolog a B para permitir lectores paralelos, y proyector a A para descargar a C sin romper independencia de WeeklyBlock. B conserva Domain y Strategy/sesión; C conserva propiedad de cada archivo Designer y MainForm. A puede trabajar en 07A si 04 todavía no ha terminado; C puede construir 07B con bloques sintéticos. No se pretende que cada ruta tenga igual número de tickets ni que cada tarea tarde lo mismo. Esta distribución es hipótesis revisable: sin datos de esfuerzo no se puede afirmar igualdad real. Si B se convierte en cuello de botella, A puede asumir pruebas de 02/04 o una implementación de estrategia con archivos propios; no editar simultáneamente contratos comunes. Todos aportan evidencia DI/AC; las coordinaciones no sustituyen desarrollo ni revisión.

### 20.6. Gestión del repo y evidencia

E4-01 confirma remoto, rama de integración, convención de branches/tickets y propietarios; no inventar estos datos. Repositorio local CEmestre-Etapa4; main e integration/etapa4 son las ramas previstas (§22). Rama por historia/subtarea, commits pequeños y significativos con ID, PR/revisión cruzada, resolver conflictos, correr regresión antes de integrar. Nunca guardar `bin`, `obj`, `.vs`, publicación o rutas locales; versionar Designer/resx generados requeridos. No merge main sin autorización. Usar README y `contracts/` para contratos individuales (nombre acordado al crear tickets). Cada contrato: ID, propósito, API real, archivos, dependencias, invariantes, errores, tests con comandos y resultados reales, desviaciones, evidencia y limitaciones. No duplicar el maestro en cada archivo.

### 20.7. Riesgos y orden de prioridad

- Prolog aún en paralelo: E4-04/05/09 usan fixture; E4-11 bloqueada hasta archivo real. Revisar con productor, no adaptar datos a ciegas.
- API común: entregar 02 delgada y estable, no introducir cuerpos vacíos como implementaciones finales.
- GUI: prueba de dos en dos en E4-07, C único dueño por archivo; si labels no cumplen, documentar alternativa antes de cambiar contrato.
- Volumen y procedencia: medir en 11; dos archivos de igual metadata pueden pertenecer a corridas diferentes.
- Entrega PDF 2-dic 08:00: DI/AC concurrentes desde ahora; si cierre 11 se retrasa, entregar evidencia disponible y declarar pendiente, no falsificar validación. La historia DI no cumple plenamente hasta comprobar criterios.
- Equipos restantes: verificación de 01; publicación y defensa en 11. No asumir resultados por la prueba local.

### 20.8. Trazabilidad mínima

RF-01: 03/04/05/09; RF-02: 02; RF-03/04/05: 05/06; RF-06/07: 08/09; RF-08/09: 07/09; RF-10: 11/14; RF-11 N/A: 10; RNF-01/02: 01/11; RNF-03: todos/14; ENT-01/02: 12/13. IDs conforme al maestro. Ninguna historia se declara implementada aquí. Próximo paso: crear repo y materializar 00/01/02 con evidencia real, después ejecutar las rutas paralelas.

## 21. Auditoría de arquitectura y backlog (línea base v1.0, revisada en v1.1)

### 21.1. Alcance y método

Revisión de requisitos, responsabilidad, dependencias, API y tipos, fronteras de datos, invariantes, algoritmos, trazabilidad, paralelismo, pruebas y riesgo. Comprobación programática de catálogo/fixture y grafo de cierre mediante Python; no se ha creado ni compilado código funcional de etapa 4. La prueba de infraestructura local previa fue confirmada por el usuario (SDK 10.0.404, Designer, integración temporal, MSTest 1/1, publicación y ejecución autónoma). La prueba de control semanal se difiere por decisión del usuario hasta E4-07.

### 21.2. Conformidad de diseño frente a requisitos

| Requisito | Evidencia de diseño | Pendiente de validación |
|---|---|---|
| Carga/unión | maestro §§7–10; E4-03/04/05 | lectores reales, errores, integración |
| Encapsulamiento | §9; E4-02 | constructores, copias defensivas y pruebas |
| Jerarquía/polimorfismo | §11; E4-06 | uso real de interfaz con 4 estrategias |
| Adapter + Strategy | §§10–11 | código, UML y demostración |
| Listar válidas/rechazadas con razón | §§12–14; E4-08/09 | pruebas de UI |
| Horario semanal con código/nombre/grupo | §§13–14; E4-07/09 | prueba gráfica en pares, posición y legibilidad |
| No repetir etapas | §§2,7–11 | inspección de código y pruebas |
| Organización/ejecutable | §§5–6,16; E4-01/11 | repo final y equipo de defensa |
| Observer adicional | N/A (tres integrantes) | no agregar al alcance |
| Integración real | §16; E4-11 | exportación Prolog y corridas reales |
| Repositorio y defensa | §17; E4-14 | commits, revisión, ensayo, entrega |
| DI/AC | §17; E4-12/13 | PDFs separados, evidencia y mediciones reales |

### 21.3. Hallazgos y correcciones

| ID | Hallazgo | Corrección registrada | Estado |
|---|---|---|---|
| A01 | E4-02 puede concentrar demasiada lógica | delimitar modelos/API, WeeklyBlock, error y sorter genérico; implementaciones propias de historias posteriores | resuelto en diseño |
| A02 | índice duplicado lector/Adapter | un índice de unión en 05; reader solo devuelve cursos | resuelto en diseño |
| A03 | 08 mezcla UI y Core | 08A sesión/formatter, 08B MainForm; propiedad de archivos explícita | resuelto en diseño |
| A04 | Prolog real no disponible | 00/04/05/09 avanzan con contrato y fixture provisional; 11 exige real | pendiente externa |
| A05 | DI/AC tienen plazo anterior al cierre del último día | trabajo concurrente desde inicio; 02-dic 08:00, cierre interno sugerido 01-dic | mitigado; entregar evidencia real |
| A06 | tests de lectores internal | InternalsVisibleTo para proyecto MSTest | resuelto en diseño |
| A07 | IReadOnlyList no garantiza inmutabilidad | copias defensivas y elementos inmutables | resuelto en diseño |
| A08 | grid puede reordenar por encabezado | desactivar sort nativo, Strategy única autoridad | resuelto en diseño |
| A09 | ordinal local se repite entre cargas | selección reseteada al Replace, conservada al ordenar | resuelto en diseño |
| A10 | conflictos Designer | un dueño activo por archivo, 08B/09 mismo dueño | mitigado |
| A11 | datos anteriores tras error | carga todo o nada y Clear; distinguir vacío/error/cancelación | resuelto en diseño |
| A12 | textos largos y horas extremas | prueba gráfica diferida a 07, scroll/escala, nombre completo dentro del bloque | pendiente prueba |
| A13 | namespaces no fuerzan límites internos | matriz y revisión de código; no añadir ensamblados innecesarios | mitigado |
| A14 | igualdad de metadata no prueba misma corrida | carpeta/registro por ejecución, sin ID inventado | pendiente prueba real |
| A15 | memoria/tiempos con muchas combinaciones | medir en 11 antes de optimizar; riesgo explícito por entrada completa | pendiente medición |
| A16 | catálogo admite cero créditos y madrugada | invariantes no negativos, minutos 0–1439; no horario fijo | resuelto en diseño |
| A17 | contratos de inicio vs cierre | 08 puede iniciar con Strategy de prueba, cierra tras 06; DI comienza antes de 11; 01 permite base compartida antes de validar restantes equipos | resuelto en diseño |
| A18 | concentración de carga en GUI | 07A proyector a A; 04 lector a B; 07B/08B/09 GUI a C; revisión y ajuste por complejidad | propuesta, equilibrio no medido |
| A19 | Insiders y varios SDK | global.json SDK estable 10.0.404/latestPatch/allowPrerelease false; build CLI independiente | local validado con archivo equivalente sin campo allowPrerelease; repetir repo real |
| A20 | fragmentos de código confundidos con implementación | firmas de diseño y pruebas planificadas explícitas; contratos individuales registran implementación | resuelto en documentación |
| A21 | integridad total vs política | comprobar suma sin recalcular resultado ni alterar dato; revisar con exportador | provisional |
| A22 | superposición visual | conservar todos los bloques y representar sin ocultarlos; no generar rechazo | pendiente prueba |

### 21.4. Dependencias y paralelismo

Módulos: Domain no depende de otros; IO/Ordering/Presentation → Domain; Application → Domain/Ordering; Desktop → Core; Tests → Core. No se permite Core → Desktop/Tests. No ciclos en este modelo. La aplicación recibe dataset, no lectores; proyección recibe Combination, no sesión. Program es punto de composición. El patrón Adapter resuelve diferencia de datos y Strategy encapsula criterio variable; no se fuerza herencia de cursos ni de combinaciones.

Se comprobó con `graphlib.TopologicalSorter` de Python el grafo de 14 elementos activos y sus dependencias de cierre internas, excluyendo E4-10. Orden topológico obtenido:

`00, 01, 13, 02, 03, 04, 06, 07, 05, 08, 09, 11, 12, 14`

Es un orden válido, no un calendario. Los prerrequisitos externos (exportación real de Prolog, equipos y artefactos) no quedan resueltos por esta comprobación. El grafo no demuestra distribución equitativa ni duración. Rutas A/B/C son propuestas sin nombres; C no espera a lectores para desarrollar 07B con WeeklyBlock de prueba, A/B pueden hacer lectores distintos una vez fijada la API. 08 cierra tras estrategias reales. Un propietario activo por archivos compartidos; contrato común cambia con revisión de consumidores.

### 21.5. Verificación programática de datos de referencia

En la auditoría de planificación se cargaron los dos JSON disponibles con Python (comprobación repetida para v1.1), se indexaron los grupos por `(codigo, numero)`, se verificó metadata exacta de cada selección, suma de créditos y se calcularon métricas desde intervalos originales agrupados por día. Resultados observados:

- Catálogo: 61 cursos, 366 claves curso/grupo, 537 sesiones, 16 cursos de cero créditos; primera hora 00:30, último fin 21:50, duración mínima 110 minutos; nombre más largo observado CS1502 (46 caracteres).
- Fixture: 5 registros, 7 selecciones, referencias y metadata 7/7 coherentes, totales 5/5 coherentes. Veredictos sintéticos, no política real.

| Ordinal | Días | Huecos | Inicio (min) | Jornada máx. | Bloques |
|---|---:|---:|---:|---:|---:|
| 1 | 2 | 800 | 450 | 620 | 4 |
| 2 | 2 | 0 | 450 | 110 | 2 |
| 3 | 2 | 20 | 450 | 230 | 4 |
| 4 | 4 | 0 | 705 | 110 | 4 |
| 5 | 0 | 0 | null | 0 | 0 |

Órdenes: días 1,2,3,4,5; huecos 2,4,3,1,5; inicio 1,2,3,4,5; jornada 2,4,3,1,5. El fixture no discrimina todos los órdenes (dos pares coinciden); complementar con A–D del maestro y casos límite. Estos resultados no son MSTest de C# ni evidencia de exportación real. Se repetirán contra la implementación, con datos sintéticos separados de reales.

### 21.6. Puertas de validación restantes

| Gate | Evidencia requerida | Estado actual |
|---|---|---|
| E4-00 | contrato provisional compartido y fixture, decisión del equipo | línea base documentada, registrar en repo |
| E4-01 | solución real, clones, SDK y smoke tests de tres integrantes | solo entorno local temporal confirmado |
| E4-02 | API compilable, invariantes, sorter de prueba | no implementado |
| E4-03/04/05 | tests IO y Adapter con fixtures, errores y regresión | no implementado |
| E4-06/07/08 | unitarias, estrategia real y prueba GUI incremental | no implementado |
| E4-09 | integración UI con fixture | no implementado |
| E4-11 | Prolog real, corridas, performance, publicación y equipo de defensa | bloqueado por salida real y software pendiente |
| E4-12/13 | PDF DI/AC con evidencia y métricas reales | pendientes |
| E4-14 | revisión de código, Git, entrega y ensayo de defensa | pendiente |

### 21.7. Decisión y limitaciones

Diseño consistente para comenzar E4-00/01/02 y después trabajo paralelo. Aprobación de planificación no implica Done de historias ni producto aprobado por docente. No se exige terminar Prolog antes de comenzar C#, ni se inventa exportación, comando productor, equipo de defensa, nombres de integrantes, rama/remoto, tickets o estimaciones. Las firmas, política de error, defaults y ownership detallados son decisiones de diseño que se documentan para coordinación y pueden refinarse con evidencia. No repetir el prototipo gráfico temporal: probar en repo real durante 07. Revisar esta auditoría al cerrar integración y antes de defensa; no declarar éxito funcional hasta contar con pruebas reales.

## 22. Protocolo de trabajo, Git y asistentes de IA

### 22.1. Instrucciones obligatorias para equipo e IA

Estas reglas se aplican a todo el repositorio y a los asistentes de programación que colaboren con el equipo. No sustituyen el enunciado ni los contratos.

#### Contexto obligatorio antes de editar

- Lee `README.md` si está disponible y este maestro, incluida la historia concreta en §20.4 y sus dependencias/criterios. Consulta §21 y los contratos individuales vigentes que afecten el cambio. Revisa los archivos reales y el estado de Git; no asumas que una historia planificada está implementada.
- Prioridad: enunciado oficial → contrato de datos acordado con productores → maestro y criterios de aceptación → decisiones de implementación documentadas. Si discrepan, identifica el conflicto y consulta al equipo antes de cambiar una API o esquema compartido. El maestro es evolutivo; no modifiques código correcto solo para satisfacer una propuesta antigua.
- La salida real de Prolog aún no está confirmada. Los fixtures no son resultados académicos reales. Consulta §§7–8, 15 y 23 de este maestro, y las fuentes originales cuando estén disponibles. No inventes campos, formatos, comandos, tests, commits, resultados o datos.

#### Alcance y arquitectura

- C#/.NET 10, WinForms, MSTest, System.Text.Json. Mantén la solución y namespaces acordados. Sin frameworks extra ni abstracciones injustificadas.
- Domain independiente; IO, Ordering y Presentation solo dependen de Domain y BCL; Application depende de Domain y Ordering. Desktop consume Core. Tests referencia Core, nunca Desktop. Respeta firmas, invariantes y nombres del maestro.
- C# carga/adapta, ordena y presenta. No genera combinaciones, valida políticas/requisitos/correquisitos ni recalcula choques. Preserva aceptadas y rechazadas, razones y horas exactas. Adapter y Strategy son los patrones acordados. Observer no es requisito para el equipo de tres.
- Mantén código del diseñador generado por Community separado de eventos y lógica dinámica. No edites Designer manualmente salvo necesidad justificada y coordinada. Un propietario activo por formulario; versiona Designer y resx necesarios.

#### Procedimiento por historia

1. Confirma ID, alcance, dependencias y archivos permitidos. Explica un plan breve y señala bloqueos. No implementes historias ajenas ni cambies archivos de otro integrante sin coordinación.
2. Implementa incrementalmente con código sencillo, legible y defendible. Si falta información material, pregunta; no inventes. No sobrescribas cambios ajenos o locales.
3. Ejecuta pruebas específicas y de regresión aplicables; si tu entorno no permite ejecutarlas, pide al integrante que las ejecute y registra qué quedó sin comprobar. No declares pruebas verdes sin resultados observados. UI exige evidencia manual además de compilación.
4. Revisa diff, dependencias, alcance y manejo de errores. Actualiza un contrato individual en `contracts/` con API real, archivos, evidencia, limitaciones y cambios justificados; registra cambios compartidos en maestro con acuerdo. No marques Done si falta un criterio de cierre.
5. Propón commits significativos con ID de historia. No hagas commit, push, merge a main, reset destructivo ni reescritura de historia sin instrucción explícita. Integra por revisión cruzada en la rama acordada. El integrante debe comprender y poder defender el código.

Si una IA no carga este archivo automáticamente, indícale expresamente que lo lea junto al maestro y al ticket antes de editar.


### 22.2. Git y colaboración

- Ramas previstas: `main` para línea base/entrega estable, `integration/etapa4` para integración, `feature/E4-XX` (o ID real de ticket) para cada historia/subtarea. Confirmar el remoto y rama actuales antes de operar. No mezclar a main sin autorización. El commit base documental es distinto de la implementación de E4-01. No subir archivos privados, compilados o corridas temporales. No sobrescribir cambios ajenos.
- Inicialización local ya observada; comprobar `git status`, `git branch --show-current`, `git remote -v`, `dotnet --version`. Si origin es incorrecto, corregir con `git remote set-url origin` y la URL real proporcionada por el propietario, o eliminarlo y agregar el remoto correcto. Nunca ejecutar un marcador de ejemplo como URL. No se conoce todavía el enlace real; no declarar conexión ni push. Revisar `git diff --cached --stat` y `git diff --cached --name-only` antes del commit. Verificar que Git no ignore `.gitignore`, maestro ni fixtures. Git no conserva carpetas vacías; usar `.gitkeep` solo donde sea útil.
- E4-01 debe entregar la solución y los proyectos reales. Comandos de creación previstos desde raíz (ejecutar en E4-01, no desde un directorio temporal ni antes de revisar archivos existentes):

```powershell
dotnet --version
dotnet new sln -n CEmestre --format sln
dotnet new classlib -n CEmestre.Core -o src/CEmestre.Core -f net10.0
dotnet new winforms -n CEmestre.Desktop -o src/CEmestre.Desktop -f net10.0
dotnet new mstest -n CEmestre.Core.Tests -o tests/CEmestre.Core.Tests -f net10.0
dotnet sln CEmestre.sln add src/CEmestre.Core/CEmestre.Core.csproj src/CEmestre.Desktop/CEmestre.Desktop.csproj tests/CEmestre.Core.Tests/CEmestre.Core.Tests.csproj
dotnet add src/CEmestre.Desktop/CEmestre.Desktop.csproj reference src/CEmestre.Core/CEmestre.Core.csproj
dotnet add tests/CEmestre.Core.Tests/CEmestre.Core.Tests.csproj reference src/CEmestre.Core/CEmestre.Core.csproj
dotnet build CEmestre.sln
dotnet test CEmestre.sln
```

Comprobar que la plantilla WinForms establezca `net10.0-windows`, `UseWindowsForms` y `WinExe`. No usar `--force` para sobrescribir archivos. Renombrar Form1 a MainForm con el IDE y verificar Designer/Program durante E4-01. Los comandos equivalentes de la solución temporal fueron probados; estos comandos con nombres definitivos aún no.

### 22.3. Plantilla de contrato individual (crear al finalizar cada historia)

Archivo recomendado `contracts/ContratoE4-XX.md` (usar ID real si cambia en tablero):

```markdown
# Contrato [ID] — [Título]
## 1. Propósito, alcance y estado real
## 2. Archivos modificados y dependencias
## 3. API pública/interna implementada (firmas y tipos)
## 4. Algoritmos, reglas e invariantes
## 5. Errores y casos límite
## 6. Pruebas: casos, comandos, resultado observado y evidencia
## 7. Criterios de aceptación: cumplido / pendiente, evidencia
## 8. Divergencias del maestro, justificación y cambios acordados
## 9. Limitaciones, integración y siguientes pasos
```

No rellenar con resultados esperados como si fueran obtenidos. Si se cambia una decisión compartida, actualizar también el maestro. No copiar todo el maestro en cada contrato.

### 22.4. Inicio de una sesión con cualquier IA

Si el asistente no lee automáticamente archivos, adjuntar este documento y el código relevante o darle acceso al repositorio. Prompt breve reutilizable:

> Lee `contracts/ContratoArquitecturaEtapa4.md` completo y los contratos individuales aplicables. Trabajaremos la historia [ID real]. Revisa el estado real de Git y los archivos antes de editar. Identifica alcance, dependencias y criterios de aceptación; propón los pasos y pruebas. Si falta información, consulta al integrante. No inventes resultados, no implementes otras historias ni modifiques APIs compartidas sin acuerdo. Trabaja incrementalmente, revisa el diff, ejecuta tests aplicables y documenta el contrato individual real. No hagas commits, merges ni push sin autorización.

`AGENTS.md` no es obligatorio para que el maestro sea autocontenido. Es recomendable como señal automática para herramientas que lo soporten; basta un archivo raíz corto con una referencia a este maestro y §22. El README puede limitarse al objetivo, estado, comandos verificados y enlace al maestro. Si conserva enlaces antiguos a backlog/auditoría, reemplazarlos por §20/§21. Los documentos académicos DI/AC sí son dos PDF separados por exigencia oficial, no quedan sustituidos por este archivo.

## 23. Datos ejecutables y reproducibilidad

### 23.1. Rutas normativas

| Ruta | Uso |
|---|---|
| `tests/fixtures/real/salida.json` | Catálogo C 3.0 real, referencia versionada autorizada. |
| `tests/fixtures/synthetic/evaluacion_prolog_fixture_provisional.json` | Veredictos sintéticos, referencia versionada, nunca resultado real. |
| `data/runs/provisional/` | Copia local opcional de ambos para probar la aplicación; ignorada por Git. |
| `data/runs/<corrida>/` | Archivos reales de una ejecución común cuando estén disponibles; ignorados por defecto. |
| `docs/referencias/` | Copias autorizadas del enunciado y contratos de otras etapas; conservar aparte si disponibles. |

El maestro incluye las especificaciones y ejemplo, pero no sustituye los bytes del catálogo real (1.23 MB). No inventar ni rellenar el catálogo manualmente. Los fixtures deben existir antes de copiarlos. Desde raíz, una vez colocados:

```powershell
if (!(Test-Path 'tests/fixtures/real/salida.json') -or !(Test-Path 'tests/fixtures/synthetic/evaluacion_prolog_fixture_provisional.json')) { throw 'Faltan los fixtures: descargue o copie los originales antes de continuar.' }
New-Item -ItemType Directory -Path 'data/runs/provisional' -Force | Out-Null
Copy-Item 'tests/fixtures/real/salida.json' 'data/runs/provisional/'
Copy-Item 'tests/fixtures/synthetic/evaluacion_prolog_fixture_provisional.json' 'data/runs/provisional/'
```

No duplicar estas copias en Git. `data/` puede contener un README versionado. Verificar que `.gitignore` tenga `/data/runs/`, no una regla que excluya todos los `*.json`. Usar `git check-ignore -v` sobre una copia local y sobre los fixtures; los fixtures deben quedar sin coincidencias. El nombre de archivo del usuario puede variar: no asumir una ruta que no existe. 

### 23.2. Identificación exacta de los archivos de referencia

- `tests/fixtures/real/salida.json`: 1232169 bytes; SHA-256 `989e43d4a7aa46b57561d740d53f35642db943cf624f558b18258f1f354b5516`.
- `tests/fixtures/synthetic/evaluacion_prolog_fixture_provisional.json`: 2027 bytes; SHA-256 `43f48f3d01a260b52bbb97a9114e910c4870271ac18c2d18ff3c6b33710ba537`.

Estos hashes identifican exclusivamente estos dos archivos de prueba; no representan un identificador de corrida compartido por los productores. Pueden verificarse con `Get-FileHash -Algorithm SHA256` en PowerShell. Si cambian por una actualización autorizada, volver a calcular y revisar los oráculos; no interpretar automáticamente un cambio de hash como dato inválido.

### 23.3. Fixture provisional completo (contenido reproducible)

Este ejemplo se conserva íntegro del archivo de planificación. Si se copia desde aquí, diferencias de salto de línea o formato pueden cambiar el hash sin cambiar el JSON. No modificar sus evaluaciones para simular salida real de Prolog.

```json
{
  "schemaVersion": "1.0",
  "combinaciones": [
    {
      "selecciones": [
        {
          "curso": "CE1101",
          "grupo": 1,
          "creditos": 3,
          "carrera": "computadores",
          "area": "computadores"
        },
        {
          "curso": "MA1403",
          "grupo": 4,
          "creditos": 4,
          "carrera": "matematica",
          "area": "matematicas"
        }
      ],
      "creditosTotales": 7,
      "cumple": true,
      "razon": null
    },
    {
      "selecciones": [
        {
          "curso": "CE1101",
          "grupo": 1,
          "creditos": 3,
          "carrera": "computadores",
          "area": "computadores"
        }
      ],
      "creditosTotales": 3,
      "cumple": false,
      "razon": {
        "codigo": "BALANCE_CARRERA",
        "carrera": "computadores"
      }
    },
    {
      "selecciones": [
        {
          "curso": "CE1101",
          "grupo": 1,
          "creditos": 3,
          "carrera": "computadores",
          "area": "computadores"
        },
        {
          "curso": "CE1104",
          "grupo": 2,
          "creditos": 3,
          "carrera": "computadores",
          "area": "computadores"
        }
      ],
      "creditosTotales": 6,
      "cumple": false,
      "razon": {
        "codigo": "LIMITE_AREA",
        "area": "computadores"
      }
    },
    {
      "selecciones": [
        {
          "curso": "CE1101",
          "grupo": 3,
          "creditos": 3,
          "carrera": "computadores",
          "area": "computadores"
        },
        {
          "curso": "MA1403",
          "grupo": 4,
          "creditos": 4,
          "carrera": "matematica",
          "area": "matematicas"
        }
      ],
      "creditosTotales": 7,
      "cumple": false,
      "razon": {
        "codigo": "INCOMPATIBILIDAD",
        "cursoA": "CE1101",
        "cursoB": "MA1403"
      }
    },
    {
      "selecciones": [],
      "creditosTotales": 0,
      "cumple": true,
      "razon": null
    }
  ]
}
```

### 23.4. Control de cambios de esta consolidación

Versión 1.1: conserva las decisiones y criterios de v1.0; incorpora backlog íntegro (§20), auditoría (§21), protocolo de IA, plantilla individual, Git y datos (§22–23). Corrige la ruta histórica `docs/contratos/` a `contracts/`. La prueba gráfica sigue diferida a E4-07; Prolog, entorno de compañeros y pruebas del repo definitivo siguen pendientes. Los comandos de creación con nombres definitivos y el uso de un AGENTS corto son propuestas operativas, no evidencia de ejecución. La verificación actual de catálogo/fixture y el grafo de cierre son comprobaciones Python de documentación, no pruebas C#.
