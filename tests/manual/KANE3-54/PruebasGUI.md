# KANE3-54 (E4-09) — Prueba manual de la GUI integrada

## Preparación

Desde la raíz del repositorio, en Windows con .NET 10 y Visual Studio Community:

```powershell
git branch --show-current
git status --short
dotnet build CEmestre.sln -c Release
dotnet test CEmestre.sln -c Release --no-build
dotnet run --project src/CEmestre.Desktop/CEmestre.Desktop.csproj -c Release --no-build
```

Registrar el commit probado, SDK, entorno, resultado y cantidad de pruebas. Usar el `Program.cs` de producción de KANE3-53, sin reemplazarlo. Abrir también MainForm mediante el Designer (Shift+F7) sin iniciar ninguna carga. La GUI no usa un contenedor DI.

Los archivos son relativos a la raíz. Catálogo base: `tests/fixtures/real/salida.json`. Evaluación base: `tests/fixtures/synthetic/evaluacion_prolog_fixture_provisional.json`. Los cinco archivos `gui_*` suministrados son casos de prueba, no salidas nuevas de Prolog: vacío, combinación vacía, todas rechazadas, referencia inexistente en la última fila y JSON truncado. Este último tiene extensión `.txt` deliberadamente; introducir la ruta manualmente o seleccionar «Todos los archivos» en Examinar. Para probar archivo inexistente, usar una ruta comprobada inexistente.

## Secuencia de pruebas

| ID | Pasos | Resultado esperado | Observado / evidencia |
|---|---|---|---|
| M01 | Abrir Designer, después ejecutar aplicación de producción. | Diseñador abre sin IO. Aplicación inicia sin datos, detalle vacío y horario sin sesiones; criterio Menos días. | Pendiente |
| M02 | Examinar catálogo y evaluación base; antes de cargar, cancelar ambos diálogos. | Cancelar conserva rutas y sesión. Cambiar rutas marca «Entradas pendientes de cargar». | Pendiente |
| M03 | Cargar catálogo y evaluación base. | 5 filas, 2 válidas, 3 rechazadas; estado cargado y tiempo de carga. | Pendiente |
| M04 | Seleccionar ordinal 2. Cambiar sucesivamente los cuatro criterios. | Se conserva ordinal 2, razón, crédito total, cursos y las 2 sesiones. Siempre 5 filas, sin filtrado. | Pendiente |
| M05 | Seleccionar por ordinal 1, 3, 4 y 5. | 4, 4, 4 y 0 bloques respectivamente; textos y razones según tabla inferior. No se acumulan bloques. | Pendiente |
| M06 | Cambiar solo la ruta de evaluación a `gui_vacio.json`, sin cargar; cancelar Examinar. Luego cargar. | Antes de cargar, dataset anterior sigue visible y estado pendiente. Después, 0 filas, sin selección/detalle ni bloques; «Dataset vacío». | Pendiente |
| M07 | Cargar `gui_combinacion_vacia.json`. | 1 fila válida, ordinal 1, total 0, detalle «Combinación sin cursos», sin bloques. No es dataset vacío. | Pendiente |
| M08 | Cargar `gui_todas_rechazadas.json`; seleccionar las 3 filas. | 3 filas, 0 válidas, estado «Todas rechazadas», razones y horarios presentes. Ordinales nuevos 1..3. | Pendiente |
| M09 | Cargar evaluación base; después `gui_json_invalido.txt`. Cerrar aviso de error. | E4_JSON_SYNTAX con mensaje y archivo; filas, detalle y horario anteriores desaparecen; controles habilitados. | Pendiente |
| M10 | Volver a evaluación base y cargar; después `gui_referencia_incompatible.json`. | Carga base recuperada. Segunda carga E4_REFERENCE (CE1101, grupo 2147483647 en combinación 2), ninguna fila parcial ni datos anteriores. | Pendiente |
| M11 | Cargar evaluación base de nuevo; borrar una ruta y pulsar Cargar. | Error de rutas incompletas y limpieza. Restablecer ruta y cargar recupera 5 filas. | Pendiente |
| M12 | Con datos visibles, escribir ruta inexistente y cargar. | E4_INPUT_IO contextual, vista limpia y posibilidad de reintentar. | Pendiente |
| M13 | Cargar par real IC (`salida.json`, `evaluacion_ic.json`); probar selección y los cuatro criterios. | 48 filas, 28 válidas; mantiene ordinal y razón en cambio de criterio. | Pendiente |
| M14 | Cargar par real IE (`salida_ie.json`, `evaluacion_ie.json`); probar selección y los cuatro criterios. | 248 filas, 162 válidas; misma conservación de identidad. | Pendiente |
| M15 | Verificar carga con breakpoint en `CombinationDataset dataset = _source.Load(...)` en MainForm (Debug/F5). | `_isLoading == true`, `rootLayout.Enabled == false`, `btnLoad.Enabled == false`, `cmbCriterion.Enabled == false`, `dgvCombinations.Enabled == false`, `lblStatus.Text == "Cargando..."`. Continuar: estado final y controles habilitados. Quitar breakpoint. | Pendiente |

### Oráculo para evaluación base

Los ordinales corresponden al orden del archivo, no a la posición visual después del ordenamiento.

| Ordinal | Total | Estado / razón | Sesiones exactas |
|---|---:|---|---|
| 1 | 7 | Válida | CE1101 grupo 1 MAR/JUE 07:30–09:20; MA1403 grupo 4 MAR/JUE 16:00–17:50 |
| 2 | 3 | No cumple el balance de la carrera computadores. | CE1101 grupo 1 MAR/JUE 07:30–09:20 |
| 3 | 6 | No cumple el límite del área computadores. | CE1101 grupo 1 MAR/JUE 07:30–09:20; CE1104 grupo 2 MAR/JUE 09:30–11:20 |
| 4 | 7 | Cursos incompatibles: CE1101 y MA1403. | CE1101 grupo 3 MIÉ/VIE 07:30–09:20; MA1403 grupo 4 MAR/JUE 16:00–17:50 |
| 5 | 0 | Válida | Sin cursos ni sesiones |

Nombres del catálogo: CE1101 «introducción a la programación», CE1104 «fundamentos de sistemas computacionales», MA1403 «matemática discreta». Comprobar código, nombre, grupo y minutos, incluso en rechazadas. La prueba de CS1502 de KANE3-52 permanece en su banco manual propio.

## Medición (Release, sin depurador)

El tiempo mostrado en la barra usa `Stopwatch`: comienza inmediatamente antes de la llamada al Adapter y termina después de `RefreshView`. Incluye lectura, unión, ordenamiento, actualización de filas/detalle y creación de controles del horario inicial. No mide todo el arranque ni el pintado posterior, ni memoria. No usar el breakpoint durante las mediciones. Cargar tres veces por par y registrar los tres tiempos (primera carga puede tener costes de inicialización); observar si existe bloqueo perceptible. No fijar un umbral sin evidencia.

| Par | 1 (ms) | 2 (ms) | 3 (ms) | Bloqueo perceptible / observación |
|---|---:|---:|---:|---|
| IC + sintético | — | — | — | Pendiente |
| IC real | — | — | — | Pendiente |
| IE real | — | — | — | Pendiente |

Registrar capturas o resultados textuales de estados, errores, selección y tiempos. No editar el programa para ejecutar el banco de KANE3-52 durante estas pruebas. No afirmar que las pruebas Core automatizan eventos WinForms: la interacción y el Designer se verifican en esta secuencia. No afirmar una corrida completa C→Racket→Prolog→C# hasta E4-11. No introducir asincronía antes de observar los resultados.
