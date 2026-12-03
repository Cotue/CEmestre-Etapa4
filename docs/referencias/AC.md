# CEmestre — Atributo Aprendizaje Continuo (AC)

Instituto Tecnológico de Costa Rica  
Escuela de Ingeniería en Computadores  
Paradigmas de Programación (CE1106)  
Etapa 4: paradigma orientado a objetos · E4-13

**Integrantes:** nombres y carnés pendientes de confirmar (equipo de tres personas).  
**Coordinación:** rol B, según la planificación.  
**Fecha de corte:** 2 de diciembre de 2026.  
**Estado:** versión para revisión y complemento individual.

## 1. Necesidades de aprendizaje

La etapa 4 implicó pasar de programas independientes en C, Racket y Prolog a un explorador orientado a objetos en C#. Además de la sintaxis del lenguaje, fue necesario comprender la interoperabilidad por archivos, la encapsulación del dominio, el polimorfismo, el desarrollo de una interfaz gráfica y las técnicas de verificación [1, 2].

El informe reconstruye las acciones respaldadas por la evidencia disponible, principalmente del integrante que compartió el desarrollo de KANE3-49, 50, 52 y 54. Los productos del equipo sirven como evidencia técnica, pero no constituyen una medición individual del dominio adquirido. No se asignan experiencias ni resultados a otros integrantes sin su confirmación.

| ID | Necesidad | Situación concreta | Evidencia |
|---|---|---|---|
| N1 | C# y .NET CLI | Configurar proyectos, SDK, referencias y distinguir biblioteca, GUI y pruebas. | KANE3-46; error de ejecución en 52. |
| N2 | Contratos e integración | Interpretar JSON exacto, validar versiones, errores y claves compuestas sin alterar veredictos. | KANE3-49, 50 y 54. |
| N3 | Diseño orientado a objetos | Aplicar Adapter y Strategy a variaciones reales y conservar identidad. | KANE3-47, 50 y 53; API y contratos. |
| N4 | WinForms y depuración | Designer, AutoScroll, clases parciales, nulabilidad, escalas y eventos. | KANE3-52. |
| N5 | Pruebas reproducibles | MSTest 4, DataRow, aserciones, regresión y diagnóstico de fixtures. | KANE3-49 y 54; logs. |
| N6 | Rendimiento y colaboración | Medir antes de optimizar, verificar ramas y preservar evidencia. | KANE3-50, 52 y 54; Stopwatch y Git. |

Estas necesidades se identificaron a partir de tareas y dificultades observadas; no provienen de un cuestionario diagnóstico inicial. Cada integrante debe confirmar las que le corresponden.

## 2. Tecnologías y fuentes de aprendizaje

Se distingue entre tecnologías recientes y tecnologías consolidadas que fueron nuevas para el contexto de trabajo. Las fuentes oficiales se presentan como recursos de consulta técnica y continuidad. No se afirma que cada integrante las haya consultado antes de implementar.

| Tecnología | Pertinencia | Evidencia y fuente |
|---|---|---|
| .NET 10 y C# 14 | Evolución reciente de plataforma, lenguaje, CLI y herramientas; distinguir SDK de runtime y fijar versiones. | SDK 10.0.404 observado y `global.json` documentado [3, 11, 12]. |
| Visual Studio Community 2026 | Designer WinForms, depuración, proyecto de inicio y convivencia con CLI. | Plantilla UserControl y recuperación del `.Designer.cs` [6, 13, 14]. |
| MSTest 4.0.2 | Pruebas parametrizadas y analizadores para detectar y reproducir fallos. | 83/83 del lector y 9/10 antes de corregir la prueba de integración [4, 8, 15]. |
| System.Text.Json y LINQ | APIs consolidadas: lectura estructural, igualdad ordinal y orden estable; conocimiento transferible a otros formatos. | Lectores, índice y proyector [4–6]. |
| IA generativa | Tecnología emergente utilizada como apoyo para revisar contratos, elaborar pruebas y diagnosticar errores; requiere contrastar las sugerencias. | Interacciones documentadas de KANE3-49, 52 y 54 [10]. |
| Git y publicación .NET | Tecnologías consolidadas para trazabilidad, ramas, reproducibilidad y distribución self-contained. | Bases verificadas; publicación final E4-11 pendiente de evidencia [2, 3, 16]. |

### 2.1. Selección crítica de fuentes

Se prioriza la documentación oficial para versiones y APIs, el enunciado y los contratos para el alcance, y el código y los logs para comprobar la ejecución. Los tutoriales y las respuestas de IA no sustituyen una prueba. La documentación debe contrastarse con la versión del SDK utilizado, evitando incorporar características preliminares sin necesidad.

Una recomendación de IA para separar manualmente el Designer produjo errores. La solución fue recuperar el estado funcional y comprobar la plantilla mediante un control experimental. Este caso muestra la importancia de reconocer cuándo descartar una recomendación, en lugar de asumir su validez.

## 3. Estrategias de aprendizaje ejecutadas

| Necesidad | Acción y evidencia | Transferencia y limitación |
|---|---|---|
| N1, N4 | Ante el aviso de que una biblioteca no puede iniciarse directamente, se identificó Desktop como ejecutable y se comprobó `dotnet run` [6, 10]. | Diferenciar compilación de una solución y ejecución de un proyecto. No se midió el tiempo de resolución. |
| N2, N3 | Se contrastaron contratos del catálogo y las evaluaciones, y se preparó el Adapter con índice por `(código, grupo)` y pruebas positivas y negativas. La base de KANE3-50 registró 170/170 [4, 5]. | Separar validación estructural de evaluación académica. No existe puntuación individual sobre patrones. |
| N4 | Pruebas incrementales de Panel AutoScroll, Label, texto largo, resize y Designer. Se registraron CS8618, CS0102 y CS0103; se recreó el UserControl con la plantilla correcta y se recompiló [6, 10]. | Aislar problemas de configuración, guardado y generación de código. No atribuir todos los fallos a WinForms. |
| N5 | Suite parametrizada del lector: 83/83. Se sustituyó `Assert.IsTrue` por una aserción específica para atender MSTEST0037. Regresión posterior de 153/153 reportada [4]. | Utilizar advertencias como retroalimentación. La cantidad de pruebas no mide por sí sola dominio de C#. |
| N5 | Un fixture renombrado produjo `E4_INPUT_IO` en lugar de `E4_JSON_SYNTAX`. Se restauró la extensión `.txt` y se repitieron las pruebas [8, 10]. | Distinguir acceso de sintaxis y comprobar nombres antes de modificar código funcional. |
| N6 | Se inspeccionaron HEAD, ramas y regresiones antes de implementar. Se añadió Stopwatch y se ejecutaron pruebas de carga; ninguna superó 80 ms según el reporte [5, 8, 10]. | Decidir con evidencia y preservar una base estable. No se comparó ejecución síncrona y asíncrona. |

### 3.1. Organización del aprendizaje autónomo

El procedimiento por historia consistió en analizar el contrato, revisar las firmas reales, implementar, ejecutar pruebas específicas y de regresión, registrar incidencias y conservar un contrato individual. Se utilizaron asistencia de IA y documentación como insumos; la comprobación se realizó en el entorno del integrante. La estrategia evita aceptar código únicamente por su apariencia, aunque todavía es necesario demostrar comprensión sin asistencia durante la defensa [2, 10].

Los registros describen el trabajo evidenciado, no una declaración de que los tres integrantes ejecutaron las mismas actividades.

## 4. Evaluación cuantitativa

### 4.1. Método

La eficacia de las estrategias de depuración se evalúa mediante indicadores técnicos antes y después de intervenir sobre la misma prueba o el mismo tipo de compilación. Se trata de una medida indirecta de aprendizaje aplicado: permite comprobar que se resolvió un problema, pero no demuestra por sí sola adquisición autónoma ni retención. No se dispone de un pretest individual.

| Registro | Indicador | Inicial | Final | Cambio y evidencia |
|---|---|---:|---:|---|
| A1 · N5 · KANE3-54 | Casos de `GuiFlowTests` aprobados | 9/10 (90 %) | 10/10 (100 %) | +10 puntos porcentuales; un fallo eliminado. Inicial observado en log; final inferido de la regresión 240/240, con diez casos nuevos [8, 10]. |
| A2 · N4 · KANE3-52 | Advertencias CS8618 al compilar la solución | 3 | 0 | Reducción de tres advertencias (100 %); builds antes y después [6, 10]. |
| A3 · N4 · KANE3-52 | Errores CS0103 al compilar | 1 | 0 | Un error eliminado; método ausente o cambios sin guardar, seguido de compilación recuperada [6, 10]. |
| A4 · N5 · KANE3-49 | Advertencias MSTEST0037 | 1 | 0 | Una advertencia eliminada según confirmación del integrante; no se recibió el log final [4, 10]. |

### 4.2. Ejemplo de cálculo: A1

- Aprobación inicial: `9 / 10 × 100 = 90 %`.
- Aprobación final: `10 / 10 × 100 = 100 %`.
- Diferencia: `100 % - 90 % = 10 puntos porcentuales`.

Los fallos pasan de uno a cero. La intervención consistió en restituir la extensión `.txt` del fixture. El lector no se modificó, de modo que el indicador permite evaluar la eficacia del diagnóstico sobre ese caso concreto.

### 4.3. Indicadores de contexto

| Registro | Resultado | Interpretación |
|---|---|---|
| Regresión del producto | 70 (47), 153 (49), 170 (base 50), 230 (53) y 240 (54) pruebas aprobadas. | Las suites crecen y cubren tareas diferentes. No corresponde calcular una mejora de aprendizaje de 70 a 240. |
| Rendimiento de la GUI | Ninguna carga reportada superó 80 ms. | Respalda mantener la carga síncrona para los casos probados. No existe valor inicial comparable ni datos de promedio o percentiles. |

Las compilaciones A2 y A3 pertenecen a la misma solución, pero la estructura del control evolucionó. No se trata de un experimento controlado de habilidad y estos resultados no deben interpretarse como una calificación personal.

## 5. Reflexión crítica

El método incremental permitió localizar fallos y corregirlos sin modificar componentes ajenos. En KANE3-54, el cambio de extensión de un fixture mostró que un fallo de acceso no implica necesariamente un defecto del parser. En KANE3-52, los problemas con las clases parciales y el guardado de archivos mostraron que la reproducibilidad requiere comprobar el código realmente almacenado en disco. Son estrategias transferibles a otros proyectos.

La principal limitación es la atribución. Hubo asistencia de IA y trabajo colaborativo, de modo que una suite aprobada no demuestra que cada integrante pueda explicar o implementar la solución de forma autónoma. Tampoco se registraron tiempos de resolución comparables, pretests, pruebas de retención o contribuciones nominales de los tres integrantes. No es válido presentar un porcentaje global de aprendizaje del equipo con estos datos.

## 6. Registro individual de evidencias

| Integrante | Necesidad y acción | Métrica inicial/final | Evidencia | Conclusión |
|---|---|---|---|---|
| Responsable de los registros 49/50/52/54 (nombre por confirmar) | N4–N5: depuración del Designer y fixtures; repetición de compilaciones y pruebas. | A1: 9/10 → 10/10; A2: 3 → 0 CS8618; A3: 1 → 0 CS0103; A4: 1 → 0 MSTEST0037 reportado. | Contratos y logs [4, 6, 8, 10]. | Eficacia técnica en casos concretos; atribución nominal y autonomía por validar. |
| Integrante restante 1 (nombre pendiente) | Sin registro individual aportado. | Sin valores verificables. | Pendiente. | Requiere aportar su evidencia. |
| Integrante restante 2 (nombre pendiente) | Sin registro individual aportado. | Sin valores verificables. | Pendiente. | Requiere aportar su evidencia. |

### 6.1. Protocolo propuesto para completar la evaluación

Cada integrante debe registrar una necesidad propia y una acción ejecutada, identificar su commit, log o ejercicio y conservar valores iniciales y finales obtenidos en condiciones comparables. Si no hay medición inicial, se pueden aplicar dos ejercicios equivalentes con la misma rúbrica, tiempo y nivel de ayuda, registrando aciertos y errores. No se deben reconstruir valores de memoria ni fechar retroactivamente actividades.

Una rúbrica breve podría evaluar cinco capacidades: explicar la autoridad de los datos, resolver una clave compuesta, distinguir errores, justificar Strategy y reproducir la compilación y las pruebas. Se aplicaría el mismo criterio de logro antes y después. Repetir el ejercicio sin IA permitiría observar transferencia y retención. Este protocolo es una propuesta; no se presenta como actividad ya ejecutada.

## 7. Cierre y limitaciones

La evidencia disponible permite documentar necesidades reales, acciones ejecutadas y cuatro indicadores técnicos comparables con las reservas indicadas. No permite afirmar una mejora individual de los tres integrantes ni certificar la adquisición autónoma de todas las capacidades.

Para completar el atributo se requiere confirmar nombres y carnés, incorporar evidencia y mediciones propias de cada integrante, realizar la revisión grupal y conservar el comprobante de entrega. El cierre de AC no depende del cierre de una historia de implementación concreta ni de E4-11.

La fecha límite oficial fue el 2 de diciembre de 2026 a las 08:00. No hay comprobante de entrega disponible y la elaboración de esta versión es posterior al plazo.

## 8. Referencias

### 8.1. Fuentes del proyecto

[1] TEC. *CESEMESTRE Etapa 4.pdf*, pp. 3–5: atributo AC, criterios y plazo.

[2] *ContratoArquitecturaEtapa4.md*, v1.1, §§5, 15, 20, 22; *BacklogScrumEtapa4.md*, E4-13.

[3] *ContratoKANE3-45.md* y *ContratoKANE3-46.md*: datos, entorno y comandos.

[4] *ContratoKANE3-49.md*, §6: 83/83, MSTEST0037 y 153/153; *ContratoKANE3-47.md*: dominio y 70 pruebas.

[5] *ContratoKANE3-50.md*, §§3–6: Adapter, rama base y 170/170 iniciales.

[6] *ContratoKANE3-52.md*, §§4, 6: pruebas progresivas, advertencias y fallos de Designer.

[7] *ContratoKANE3-53.md*, §6: 230 pruebas y GUI con IC/IE.

[8] *ContratoKANE3-54.md*, §6: 9/10 inicial, 240/240 final reportado, extensión y tiempos.

[9] `tests/manual/KANE3-54/PruebasGUI.md`: procedimiento de escenarios manuales y medición; no equivale a resultados individuales.

[10] Registros de terminal y confirmaciones del integrante durante KANE3-49, 50, 52 y 54.

### 8.2. Fuentes oficiales de consulta técnica

[11] Microsoft Learn. [Novedades de .NET 10](https://learn.microsoft.com/es-es/dotnet/core/whats-new/dotnet-10/overview).

[12] Microsoft Learn. [Novedades de C# 14](https://learn.microsoft.com/es-es/dotnet/csharp/whats-new/csharp-14).

[13] Microsoft Learn. [Visual Studio 2026 release notes](https://learn.microsoft.com/en-us/visualstudio/releases/).

[14] Microsoft Learn. [Panel Control Overview (Windows Forms)](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/panel-control-overview-windows-forms).

[15] Microsoft Learn. [Data-driven testing in MSTest](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-mstest-writing-tests-data-driven).

[16] Microsoft Learn. [.NET application publishing overview](https://learn.microsoft.com/en-us/dotnet/core/deploying/).

Se conservan las fuentes técnicas de la versión PDF, cuyo corte de consulta fue el 2 de diciembre de 2026. Su inclusión no implica que los integrantes las hayan leído históricamente sin un registro de esa actividad.
