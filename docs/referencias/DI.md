# CEmestre — Atributo Diseño (DI)

Instituto Tecnológico de Costa Rica  
Escuela de Ingeniería en Computadores  
Paradigmas de Programación (CE1106)  
Etapa 4: paradigma orientado a objetos · E4-12

**Integrantes:** nombres y carnés pendientes de confirmar (equipo de tres personas).  
**Coordinación:** rol A, según la planificación.  
**Fecha de corte:** 2 de diciembre de 2026.  
**Estado:** versión para revisión del equipo.

## 1. Problema y alcance

CEmestre apoya la construcción de horarios de matrícula. La cuarta etapa integra los resultados producidos por C, Racket y Prolog mediante una aplicación de escritorio en C#. El problema de diseño consiste en reconciliar representaciones de datos diferentes, preservar los resultados de la evaluación académica y presentar los horarios de forma comprensible, sin repetir las responsabilidades de las etapas anteriores [1, 2].

La aplicación consume el catálogo de C (esquema 3.0) y las evaluaciones de Prolog (esquema 1.0). No ejecuta automáticamente los productores ni genera nuevas combinaciones. El uso de C# está autorizado por el apartado 7.3 del enunciado; la distribución prevista es una aplicación .NET para Windows x64.

## 2. Requisitos de diseño

### 2.1. Requisitos funcionales

| ID | Requisito verificable | Historia asociada |
|---|---|---|
| RF-01 | Cargar ambos archivos y unificar sus datos sin perder resultados. | E4-03, 04, 05, 09 |
| RF-02 | Representar el dominio mediante clases encapsuladas y colecciones de lectura. | E4-02 |
| RF-03/04 | Utilizar interfaces, polimorfismo y cuatro criterios intercambiables de ordenamiento. | E4-02, 06 |
| RF-05 | Aplicar los patrones Adapter y Strategy. | E4-05, 06 |
| RF-06/07 | Listar todas las combinaciones y razones; permitir seleccionar el criterio. | E4-08, 09 |
| RF-08/09 | Representar el horario semanal con código, nombre completo, grupo y posición temporal real. | E4-07, 09 |
| RF-10 | Integrar las cuatro etapas y defender el sistema con parámetros variables. | E4-11, 14 |
| RF-11 | Observer adicional. No aplica al equipo de tres integrantes. | Excluido |

### 2.2. Requisitos no funcionales y entregables

| ID | Requisito | Historia asociada |
|---|---|---|
| RNF-01 | Separar responsabilidades en namespaces y proyectos. | E4-01, 02 |
| RNF-02 | Compilar, probar y distribuir de forma reproducible. | E4-01, 11 |
| RNF-03 | Registrar commits significativos de los tres integrantes. | Todas, E4-14 |
| ENT-01/02 | Entregar un PDF separado para DI y otro para AC. | E4-12, 13 |

Los identificadores proceden del contrato maestro v1.1, apartado 2, y del enunciado oficial [1–3].

## 3. Alternativas de solución

### 3.1. Alternativa A: unión de dos archivos en C#

El catálogo mantiene la autoridad sobre nombres y sesiones. El Adapter construye un índice de cursos y grupos, une las selecciones de Prolog con las referencias del catálogo y entrega objetos del dominio a la interfaz. Se deben seleccionar archivos de una misma corrida y comprobar la coincidencia de los metadatos.

```mermaid
flowchart LR
    C["Catálogo C 3.0<br/>Nombres y sesiones"] --> A["Adapter C#<br/>Índice y validación"]
    P["Evaluación Prolog 1.0<br/>Selecciones y veredictos"] --> A
    A --> D["Dominio y GUI"]
```

*Figura 1. Alternativa A: integración de dos entradas externas mediante una frontera de adaptación. Fuente: [2, §4.1].*

### 3.2. Alternativa B: evaluación autocontenida aguas arriba

El productor de resultados propaga los nombres y las sesiones del catálogo hasta una salida autocontenida. Puede repetir los datos por selección o incluir una sección normalizada en el mismo archivo. C# adapta una única entrada al dominio. Es viable si se coordina el nuevo contrato de exportación y se comprueba su regresión; reduce la posibilidad de seleccionar archivos de corridas distintas.

```mermaid
flowchart LR
    C["Catálogo C"] --> R["Racket"]
    R --> P["Prolog / exportador"]
    C --> P
    P --> J["JSON autocontenido"]
    J --> A["Adapter C#"]
    A --> D["Dominio y GUI"]
```

*Figura 2. Alternativa B: propagación de datos hacia el productor de resultados. Fuente: [2, §4.2].*

Ambas alternativas permiten satisfacer RF-01 a RF-09 si se implementan las validaciones correspondientes. La segunda no se descarta por inviabilidad, sino por el impacto de modificar el contrato de datos y distribuir de otra forma la responsabilidad de integración.

## 4. Comparación y selección

### 4.1. Comparación técnica

La comparación es cualitativa. No se asignan pesos, costos monetarios ni resultados experimentales a una alternativa que no fue construida. Se priorizan los requisitos obligatorios y el impacto sobre los productores existentes [2, §4].

| Criterio | A: dos archivos | B: archivo autocontenido |
|---|---|---|
| Compatibilidad | Consume los esquemas 3.0 y 1.0 existentes. | Requiere acordar y validar una nueva exportación. |
| Integridad y procedencia | Detecta referencias y metadatos diferentes; no demuestra misma corrida. | Reduce errores de selección; todavía requiere asegurar la procedencia y coherencia interna. |
| Recursos y tamaño | Índice local O(G), con referencias compartidas a `Course` y `CourseGroup`. | La repetición puede aumentar el tamaño; una sección normalizada reduce duplicación. |
| Mantenibilidad | Aísla la adaptación en IO y conserva la autoridad de cada productor. | Simplifica la entrada de la GUI, pero exige coordinación y cambios aguas arriba. |
| Experiencia de uso | Dos rutas; exige identificar el par correspondiente. | Una sola ruta; menor esfuerzo de selección. |
| Rendimiento | Cargas probadas reportadas de hasta 80 ms, sin incluir toda la corrida. | No hay prototipo ni medición comparable. |

### 4.2. Factores de ingeniería

| Factor | Pertinencia y valoración |
|---|---|
| Recursos, costos y ciclo de vida | Reutilizar los contratos, equipos y herramientas existentes reduce el alcance previsto de los cambios. B podría reducir errores operativos futuros a cambio de modificar los productores. No se midieron horas, costos monetarios ni costo total. |
| Salud y seguridad públicas | No se controlan equipos físicos ni procesos críticos. La pertinencia es indirecta: prevenir información académica incorrecta mediante validaciones y errores explícitos. La aplicación no garantiza la matrícula. |
| Social y cultural | Interfaz en español, semana de lunes a sábado, nombres exactos y texto además del color. Ambas alternativas pueden ofrecer estas propiedades. No se realizaron estudios con usuarios ni una evaluación de accesibilidad completa. |
| Ambiente y carbono neto cero | La reutilización de objetos y equipos, junto con la ausencia de un servidor dedicado, evita introducir recursos innecesarios en el diseño. No se dispone de consumo energético ni inventario de emisiones; no se afirma ahorro medido ni cumplimiento de carbono neto cero. |

### 4.3. Decisión

Se selecciona la alternativa A por su menor impacto sobre los productores existentes, la reutilización de datos y la separación explícita de responsabilidades. La alternativa B podría resultar preferible si la exportación autocontenida se convierte en un contrato estable y se demuestra que reduce errores o costos.

Se utiliza Windows Forms por el alcance de escritorio y la validación del Designer. WPF era una opción viable, pero no se midieron comparativamente su rendimiento ni su curva de aprendizaje.

## 5. Diseño final

### 5.1. Arquitectura general

Cada etapa se ejecuta independientemente y se comunica por archivos. Racket genera y filtra combinaciones; Prolog evalúa sus políticas; C# es el consumidor final. El catálogo aporta nombres y horarios, mientras que Prolog aporta selecciones, total de créditos, estado y razón [1–3].

```mermaid
flowchart TD
    C["C: catálogo y elegibilidad"] --> R["Racket: combinaciones"]
    R --> P["Prolog: evaluación"]
    C --> CJ["Catálogo JSON 3.0"]
    P --> PJ["Evaluaciones JSON 1.0"]
    CJ --> A["C#: Adapter"]
    PJ --> A
    A --> D["CombinationDataset"]
```

*Figura 3. Bloques de integración. La ejecución nueva de las cuatro etapas con parámetros distintos todavía requiere evidencia de E4-11.*

### 5.2. Estructura interna

```mermaid
flowchart TD
    DT["Desktop: Program y MainForm"] --> IO["Core.IO: lectores y Adapter"]
    DT --> AP["Core.Application: ExplorerSession"]
    DT --> OR["Core.Ordering: Strategy y Sorter"]
    DT --> PR["Core.Presentation: proyector y razones"]
    T["Core.Tests: MSTest"] --> IO
    T --> AP
    T --> OR
    T --> PR
    AP --> OR
    IO --> D["Core.Domain"]
    AP --> D
    OR --> D
    PR --> D
    T --> D
```

*Figura 4. Dependencias lógicas. Desktop y Core.Tests referencian Core; sus namespaces internos no son ensamblados separados [2, §6; 4–9].*

`Program` compone manualmente `JsonFilesCombinationAdapter`, los cuatro criterios, `ExplorerSession` y `MainForm`. El constructor sin argumentos del formulario inicializa el diseño; el constructor de producción recibe las dependencias y registra eventos. Core no depende de WinForms. No se utiliza un contenedor de inyección de dependencias ni el patrón Observer adicional.

Plataforma documentada: SDK 10.0.404, Core y pruebas `net10.0`, Desktop `net10.0-windows` con salida `WinExe`, Visual Studio Community 2026 y MSTest 4.0.2 [3, 4, 9].

### 5.3. Modelo de dominio

```mermaid
classDiagram
    class CombinationDataset {
        +Combinations
    }
    class Combination {
        +Ordinal
        +TotalCredits
        +IsAccepted
    }
    class RejectionReason {
        +Kind
        +Career
        +Area
        +CourseA
        +CourseB
    }
    class CourseSelection {
        +Course
        +Group
    }
    class Course {
        +Code
        +Name
        +Credits
        +Career
        +Area
    }
    class CourseGroup {
        +Number
        +Blocks
    }
    class ScheduleBlock {
        +Day
        +StartMinute
        +EndMinute
    }
    CombinationDataset "1" --> "0..*" Combination : contiene
    Combination "1" --> "0..1" RejectionReason
    Combination "1" --> "0..*" CourseSelection
    CourseSelection --> "1" Course : referencia
    CourseSelection --> "1" CourseGroup : referencia
    Course "1" --> "0..*" CourseGroup
    CourseGroup "1" --> "0..*" ScheduleBlock
```

*Figura 5. UML simplificado del dominio y sus relaciones [4]. Las selecciones reutilizan instancias del catálogo.*

Las clases exponen propiedades de lectura y copias defensivas de colecciones. Los números de grupo son positivos; las sesiones cumplen `0 <= inicio < fin < 1440`. La razón es nula si y solo si la combinación es aceptada. El dataset admite cero combinaciones y sus ordinales son únicos. El Adapter asigna los ordinales por carga. El dominio no implementa políticas académicas.

### 5.4. Patrón Adapter

```mermaid
classDiagram
    class ICombinationSource {
        <<interface>>
        +Load(catalogPath, evaluationPath) CombinationDataset
    }
    class JsonFilesCombinationAdapter {
        +Load(catalogPath, evaluationPath) CombinationDataset
        -BuildIndex()
        -ResolveSelection()
    }
    class CatalogJsonReader {
        ~Read(path) IReadOnlyList~Course~
    }
    class EvaluationJsonReader {
        ~Read(path) IReadOnlyList~EvaluationRow~
    }
    class MainForm
    class CombinationDataset
    MainForm ..> ICombinationSource : cliente
    JsonFilesCombinationAdapter ..|> ICombinationSource
    JsonFilesCombinationAdapter --> CatalogJsonReader
    JsonFilesCombinationAdapter --> EvaluationJsonReader
    JsonFilesCombinationAdapter ..> CombinationDataset : construye
```

*Figura 6. UML del patrón Adapter, E4-05 / KANE3-50 [5, 6].*

El Adapter construye una API común sobre las dos representaciones externas. Indexa una vez por carga mediante la clave exacta `(código, número de grupo)`, resuelve cada selección y conserva el resultado de Prolog. No devuelve un dataset parcial si existen referencias ausentes o ambiguas, metadatos discrepantes o grupos seleccionados sin sesiones.

### 5.5. Patrón Strategy y ordenamiento

```mermaid
classDiagram
    class IOrderingCriterion {
        <<interface>>
        +Id
        +Label
        +Score(combination)
    }
    class FewerDaysCriterion
    class FewerGapsCriterion
    class EarlierAverageStartCriterion
    class ShorterLongestDayCriterion
    class CombinationSorter {
        +Sort(source, criterion)
    }
    class ExplorerSession {
        +ChangeCriterion(criterion)
    }
    FewerDaysCriterion ..|> IOrderingCriterion
    FewerGapsCriterion ..|> IOrderingCriterion
    EarlierAverageStartCriterion ..|> IOrderingCriterion
    ShorterLongestDayCriterion ..|> IOrderingCriterion
    CombinationSorter ..> IOrderingCriterion : Score
    ExplorerSession ..> CombinationSorter
    ExplorerSession --> IOrderingCriterion : criterio activo
```

*Figura 7. UML del patrón Strategy. El sorter utiliza la interfaz sin conocer una estrategia concreta [2, §11; 8, 9].*

| Criterio (menor es mejor) | Algoritmo |
|---|---|
| Menos días | Contar días ocupados distintos. |
| Menos huecos | Ordenar intervalos por día; acumular `max(0, inicio - finOcupado)` y actualizar `finOcupado` con el máximo. |
| Inicio promedio más temprano | Promedio decimal de la primera hora de cada día ocupado. |
| Menor jornada máxima | Máximo diario de la diferencia entre último fin y primer inicio, incluidos los huecos. |

`CombinationSorter` conserva aceptadas y rechazadas, calcula `Score` una vez por elemento, ubica las combinaciones vacías al final y los valores nulos después de las puntuaciones disponibles; desempata por ordinal. Devuelve una colección nueva. `ExplorerSession` conserva la selección por ordinal al cambiar criterio y selecciona la primera combinación al recargar, si existe [2, §11–12; 8].

### 5.6. Proyección y geometría del horario

`WeeklyScheduleProjector` recorre las selecciones y sesiones, crea un `WeeklyBlock` por sesión y ordena establemente por día, inicio y fin. Su complejidad temporal es O(B log B), con B sesiones. El control WinForms recibe únicamente `IReadOnlyList<WeeklyBlock>`; dispone seis columnas y asigna carriles laterales a intervalos simultáneos. Al reconstruir, libera los controles dinámicos anteriores. No vuelve a calcular choques [7].

La posición y altura se obtienen mediante:

- `y(t) = 48 + (t - baseMinute) × escala`
- `altura = (fin - inicio) × escala`

La escala es común a todo el horario y aumenta cuando el texto no cabe. Cada carril tiene un ancho mínimo de 240 px. El código, nombre completo, grupo y horario se muestran dentro del bloque; el desplazamiento y el texto accesible apoyan la lectura. La asignación de carriles puede costar O(B²) y una sesión extremadamente corta puede producir un lienzo muy alto.

## 6. Flujo de carga e interacción

```mermaid
stateDiagram-v2
    [*] --> SinDatos
    SinDatos --> Pendientes : editar rutas
    Pendientes --> Cargando : cargar
    Cargando --> Error : fallo y limpieza
    Cargando --> Vacio : N = 0
    Cargando --> Disponible : N > 0 y válidas > 0
    Cargando --> Rechazadas : N > 0 y válidas = 0
    Error --> Pendientes : corregir rutas
    Error --> Cargando : reintentar
    Vacio --> Pendientes : editar rutas
    Disponible --> Pendientes : editar rutas
    Rechazadas --> Pendientes : editar rutas
    Vacio --> Cargando : recargar
    Disponible --> Cargando : recargar
    Rechazadas --> Cargando : recargar
    note right of Disponible
        Seleccionar una combinación vacía:
        detalle sin cursos, horario sin bloques.
    end note
```

*Figura 8. Estados principales de la GUI. Editar rutas conserva la sesión anterior hasta cargar; cancelar Examinar no cambia el estado. Una combinación vacía es una condición del detalle y no un dataset vacío [9].*

### 6.1. Algoritmo de carga

1. Examinar modifica la ruta solo al confirmar. Cargar valida ambas rutas, activa el estado de carga, bloquea la interacción y repinta el indicador.
2. El Adapter lee y valida los archivos, construye el índice y resuelve las selecciones. El costo promedio de construcción y consulta del índice es O(G + S), para G grupos y S selecciones; a ello se suman lectura, copias y verificación de pertenencia.
3. `ExplorerSession.Replace` ordena el dataset y selecciona la primera combinación. `MainForm` reconstruye la tabla, el detalle y el horario.
4. Ante un error de datos, se limpia la sesión y se presenta el código, la ruta y el contexto. El bloque `finally` restaura la interacción.
5. Cambiar criterio reordena el dataset original; cambiar fila selecciona por ordinal y proyecta las sesiones correspondientes [6, 8, 9].

### 6.2. Manejo de errores

| Código | Condición |
|---|---|
| `E4_INPUT_IO` | Archivo inexistente o inaccesible. |
| `E4_JSON_SYNTAX` | Sintaxis JSON inválida o truncada. |
| `E4_SCHEMA` | Versión, campo, tipo, total o razón incoherente. |
| `E4_REFERENCE` | Referencia ausente, ambigua o metadatos distintos. |
| `E4_SCHEDULE` | Día, hora, intervalo o grupo seleccionado sin bloques. |

Los errores técnicos no se convierten en rechazos académicos. La carga permanece síncrona: las pruebas reportadas no superaron 80 ms. `Stopwatch` mide carga, ordenamiento y actualización de controles, no el arranque, los diálogos, el pintado posterior ni la memoria. No se conocen los tiempos individuales ni el comportamiento a gran escala [9].

## 7. Validación del diseño

V: verificado por registro o resultado reportado. P: evidencia parcial o pendiente. NA: no aplicable. Los resultados no se presentan como una ejecución independiente adicional ni como cobertura exhaustiva.

| Requisito | Estado | Evidencia y límite |
|---|---|---|
| RF-01 | V | KANE3-49: 83/83 pruebas del lector; KANE3-54: integración Core y recarga. |
| RF-02 | V | KANE3-47: 70/70; clases, invariantes y API de lectura. |
| RF-03/04/05 | V | Composición de cuatro estrategias, Adapter y polimorfismo observados en Program y sesión; integración 53/54. El contrato individual 51 no estuvo disponible para esta revisión. |
| RF-06/07 | V | KANE3-53 registra selección por ordinal, lista de aceptadas/rechazadas y cuatro criterios; KANE3-54 confirma el flujo manual global. |
| RF-08/09 | P | Proyector aprobado y pruebas básicas 07B confirmadas; KANE3-53 registra detalle y horario con datos reales. Faltan registros individuales de superposición, extremos y lectura final por DPI. |
| RF-10 | P | Carga de pares IC/IE reportada; no hay logs de dos corridas nuevas completas ni defensa. |
| RF-11 | NA | Observer excluido para el equipo de tres. |
| RNF-01 | V | Tres proyectos y namespaces observados. |
| RNF-02 | P | Build Debug correcto y regresión 240/240 reportada sin configuración explícita. Release limpio y publicación final pendientes de evidencia. |
| RNF-03 | P | Ramas y commits/push reportados; autoría de los tres integrantes e historial final por verificar. |
| ENT-01/02 | P | Documentos elaborados; revisión grupal y comprobante de entrega pendientes. |

### 7.1. Cardinalidades de referencia

| Evaluación | Combinaciones | Válidas | Rechazadas | Selecciones |
|---|---:|---:|---:|---:|
| Sintética | 5 | 2 | 3 | 7 |
| IC | 48 | 28 | 20 | 240 |
| IE | 248 | 162 | 86 | 1324 |

Los conteos se recalcularon sobre los tres JSON disponibles y coinciden con [5, 8, 9]. No se dispone localmente del catálogo IE para repetir su unión; KANE3-53 reporta su carga correcta. El fixture sintético no representa una evaluación académica real.

## 8. Limitaciones y cierre

La evidencia disponible respalda el funcionamiento interno de C# con fixtures y la selección por identidad, pero no certifica una corrida nueva de las cuatro etapas ni la entrega en plazo.

| Verificación pendiente | Evidencia necesaria |
|---|---|
| Dos corridas completas con parámetros distintos | Versiones, comandos reales C/Racket/Prolog, entradas, salidas, carpeta de corrida, códigos de salida, conteos, razones y bloques. |
| Release y publicación final | Clon limpio, restore, build y test Release, publicación win-x64 self-contained y ejecución fuera del repositorio y en el equipo de defensa. |
| Medición representativa | Tamaños de archivos, cantidades, tiempos individuales, equipo, configuración y memoria si se mide. |
| Revisión y entrega | Integrantes y carnés, revisión grupal, hash final y comprobante de entrega. |

Persisten riesgos de procedencia: no existe un `runId` compartido, y la coincidencia de metadatos no prueba que dos archivos pertenezcan a la misma corrida. Los lectores difieren en el tratamiento de propiedades duplicadas y UTF-8. Las sesiones muy cortas y distintas pantallas requieren validación gráfica adicional. Las pruebas Core no automatizan eventos WinForms [6, 7, 9].

La fecha límite oficial fue el 2 de diciembre de 2026 a las 08:00, por TEC-Digital. La elaboración de esta versión es posterior al plazo; no existe comprobante de entrega oportuna en la evidencia disponible.

## 9. Referencias documentales

[1] TEC. *CESEMESTRE Etapa 4.pdf*, pp. 1–5. Enunciado, requisitos, atributos y autorización C# (7.3).

[2] *ContratoArquitecturaEtapa4.md*, v1.1 consolidado, 26/11/2026, §§2–15, 20–23; *BacklogScrumEtapa4.md*, E4-12.

[3] *ContratoKANE3-45.md* y *ContratoKANE3-46.md*: datos, SDK, infraestructura y rama.

[4] *ContratoKANE3-47.md*, §§3–7: modelo, API y pruebas.

[5] *ContratoKANE3-48.md* y *ContratoKANE3-49.md*, §§3–7: lectores.

[6] *ContratoKANE3-50.md*, §§3–9: Adapter, índice y límites.

[7] *ContratoKANE3-52.md*, §§3–9: proyección, geometría y pruebas gráficas.

[8] *ContratoKANE3-53.md*, §§3–9: sesión, formatter, composición y GUI.

[9] *ContratoKANE3-54.md*, §§3–9: estados, pruebas, medición y pendientes.

[10] Registros de terminal aportados durante KANE3-49, 50, 52 y 54, confirmaciones del integrante y fixtures `evaluacion_prolog_fixture_provisional.json`, `evaluacion_ic.json` y `evaluacion_ie.json`.
