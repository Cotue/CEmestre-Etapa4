# Contrato KANE3-55 (E4-11) — Integración real y publicación

## 1. Propósito, alcance y estado real

Demostrar que las cuatro etapas funcionan juntas con datos de una misma corrida (C → Racket → Prolog → C#), en al
menos dos corridas con parámetros distintos, y que la aplicación se compila, prueba y publica de forma reproducible
desde un clon limpio.

**Estado (2 de diciembre de 2026):** criterios 1, 2, 3 y 5 cumplidos con evidencia; criterio 4 cumplido en el equipo
de desarrollo y **pendiente en el equipo de defensa** (§6.4). Lo que dice «pendiente» no se ha ejecutado y no se
declara cubierto.

Rama `feature/KANE3-55`, creada desde `feature/KANE3-54` (contiene KANE3-45 a KANE3-54). No se fusiona a `main`
en esta historia; el merge corresponde a E4-14 (KANE3-58) con acuerdo del equipo.

## 2. Archivos

| Archivo | Cambio |
|---|---|
| `scripts/Invoke-Corrida.ps1` | Nuevo. Ejecuta una corrida C → Racket → Prolog con los comandos de cada productor y guarda salidas, entradas, log y `procedencia.json`. |
| `scripts/corridas-e4-11.ps1` | Nuevo. Sin parámetros, las dos corridas de evidencia (IC e IE) guardadas como fixtures; con `-Etiqueta -Plan -Tsv -Preferencias -Historial -Politica [-Fixture]`, una corrida a la medida. |
| `scripts/Verificar-Publicacion.ps1` | Nuevo. Clon limpio, restore/build/test Release, publicación self-contained win-x64, copia fuera del repo, zip y ejecución. |
| `tests/CEmestre.Core.Tests/Integration/RealRunTests.cs` | Nuevo. Verifica las corridas reales contra sus JSON originales y mide la carga. |
| `tests/fixtures/runs/ic-20261202-1807/`, `ie-20261202-1807/` | Nuevo. Corridas reales completas con procedencia. |
| `.gitattributes` | `tests/fixtures/runs/** -text`: Git no convierte saltos de línea en las corridas (ver §8). |
| `evidencias/KANE3-55/` | Nuevo. `verificacion.log` (clon limpio y publicación) y `mediciones-e4-11.md`. |
| `README.md` | Reescrito con el estado real, comandos de los productores, corridas, publicación, resultados y limitaciones. |
| `contracts/ContratoArquitecturaEtapa4.md` | §24: integración real. |

No se modificó código de producción de Core ni de Desktop, ni los lectores E4-03/E4-04 ni el Adapter E4-05.

## 3. Procedimiento

### 3.1 Corridas reales (criterio 1)

Comandos confirmados en los repositorios de los productores y usados tal cual por `corridas-e4-11.ps1`:

| Etapa | Repositorio | Comando |
|---|---|---|
| C | `Paradogmas` | `mingw32-make clean; mingw32-make; .\cemestre.exe <tsv> <historial.txt> <salida.json> <IC\|IE>` |
| Racket | `ParadogmasRKT` | `racket src/main.rkt <catalogo.json> <preferencias.json> <salida.json>` |
| Prolog | `ParadogmasPL` | `swipl -q -s src/main.pl -- <combinaciones.json> <politica.pl> <salida.json>` |

`Invoke-Corrida.ps1` registra por paso el comando, el commit Git del productor (y si tenía cambios sin commit), la
salida de consola, el exit code y la duración; exige exit code 0 y que la salida se haya regenerado en ese paso (no
reutiliza archivos viejos). Copia entradas (TSV, historial, preferencias, política) y salidas, con bytes y SHA-256, a
`data/runs/<corrida>/` y, con fixture, a `tests/fixtures/runs/<corrida>/`. Las versiones de `racket`, `swipl`, `gcc`
y `mingw32-make` quedan en `procedencia.json` de cada corrida.

| Corrida | Parámetros que cambian |
|---|---|
| `ic-20261202-1807` | Plan `IC`, `data/clean/compu_V3.tsv`, `preferencias_ic.json` |
| `ie-20261202-1807` | Plan `IE`, `data/clean/electro_V3.tsv`, `preferencias_ie.json` |

Comunes: historial `data/historiales/historial.txt` (`MA0101 FI1101 MA1102 FI1102 FI1201`); política
`data/policy/politica.pl` de ParadogmasPL.

### 3.2 Verificación contra el contrato (criterio 2)

`RealRunTests.HayAlMenosDosCorridasRealesConProcedenciaYResultadosDistintos`: al menos dos corridas, tres pasos con
exit code 0 cada una, SHA-256 de `catalogo.json` y `evaluacion.json` igual al registrado al producirlos y
evaluaciones distintas entre corridas.

`RealRunTests.CorridasRealesSeCarganCompletasExploranYSeMiden`, por corrida, con los JSON originales como oráculo:
- versiones `3.0` y `1.0`; cardinalidad; ordinal 1..N; total, estado y razón (tipo y payload) de cada combinación;
- cada selección: curso, grupo, créditos, carrera y área; nombre del curso y bloques del grupo contra el catálogo;
- exploración con los cuatro criterios: se conservan las N combinaciones y la selección (una rechazada) por ordinal;
- proyección semanal de muestras (primera, última, primera rechazada, primera aceptada) contra el catálogo.

Casos requeridos presentes en datos reales: combinaciones válidas y rechazadas en ambas corridas, y los tres tipos de
razón (`BALANCE_CARRERA`, `LIMITE_AREA`, `INCOMPATIBILIDAD`) en ambas (§6.1). Ningún caso tuvo que suplirse con
fixtures sintéticos.

Recarga y uso en la GUI: carpeta publicada, ejecutada fuera del repositorio (§6.2).

### 3.3 Mediciones (criterio 3)

La segunda prueba carga cada corrida una vez para calentar y cinco veces medidas (mín/mediana/máx), mide bytes
asignados por una carga (`GC.GetAllocatedBytesForCurrentThread`), memoria retenida por un dataset
(`GC.GetTotalMemory(true)` antes y después) y el tiempo de reordenar con los cuatro criterios. Escribe
`mediciones-e4-11.md` en la salida de pruebas. No se fijan umbrales: se registran los valores observados.

### 3.4 Clon limpio y publicación (criterio 4)

```powershell
powershell -ExecutionPolicy Bypass -File scripts\Verificar-Publicacion.ps1 -Rama feature/KANE3-55
```

Pasos registrados en `verificacion.log` con exit code y duración: `git clone`, `git log -1`, `dotnet --version`,
`restore`, `build -c Release`, `test -c Release`, `publish -r win-x64 --self-contained true`; copia de la carpeta
publicada fuera del repositorio, zip y ejecución del `.exe` desde esa copia.

## 4. Decisiones

- Los comandos de los productores se toman de sus repositorios y se guardan como texto en `procedencia.json`, tal
  como se ejecutaron.
- Las corridas se versionan como fixtures en `tests/fixtures/runs/` para que la regresión las verifique en cualquier
  clon; `data/runs/` sigue ignorado. Las corridas a la medida (defensa) no se guardan como fixture salvo `-Fixture`.
- `RealRunTests` es `[DoNotParallelize]` para que la medición de memoria no se mezcle con otras pruebas. Sin
  corridas presentes, sus pruebas quedan inconclusas en vez de fallar, para no bloquear la regresión de otras ramas.
- Las mediciones se hacen en el proceso de pruebas, no en la GUI; el tiempo de la barra de estado de MainForm es
  contraste manual.
- El zip publicado (117.4 MB) no se versiona; se conserva fuera del repositorio para el equipo de defensa.

## 5. Errores y casos límite

- Un paso con exit code distinto de 0, sin salida o con salida no regenerada detiene la corrida y deja el log.
- Si un productor cambia de esquema, la verificación falla con la corrida y la combinación concretas; se corrige en
  E4-03/04/05 o se devuelve al productor, sin adaptar datos a ciegas.
- Si Git altera los bytes de una corrida, la comprobación de SHA-256 falla (caso observado, §8).

## 6. Resultados observados

### 6.1 Corridas

Equipo de desarrollo, Windows NT 10.0.26200, 2 de diciembre de 2026.

| Corrida | Exit codes C / Racket / Prolog | Combinaciones | Aceptadas | Balance | Área | Incompat. | Selecciones |
|---|---|---:|---:|---:|---:|---:|---:|
| `ic-20261202-1807` | 0 / 0 / 0 | 48 | 28 | 16 | 1 | 3 | 240 |
| `ie-20261202-1807` | 0 / 0 / 0 | 248 | 162 | 24 | 14 | 48 | 1324 |

| Corrida | Catálogo (bytes) | Evaluación (bytes) | Cursos | Grupos | Sesiones |
|---|---:|---:|---:|---:|---:|
| IC | 1 232 169 | 35 475 | 61 | 366 | 537 |
| IE | 1 746 833 | 193 040 | 65 | 426 | 605 |

En ambas corridas, aceptadas + rechazadas = combinaciones de Racket = resultados de Prolog = filas en C#.

### 6.2 Verificación

| Prueba | Resultado |
|---|---|
| `dotnet test -c Release` en clon limpio (regresión completa) | 242/242, exit code 0 |
| `RealRunTests` (incluidas en las 242) | superadas para las dos corridas |
| GUI con corrida real, carpeta publicada fuera del repo | IE cargada: 248 filas, 162 válidas; cambio de criterio y selección de una rechazada con su razón; ventana cerrada con exit code 0 |

### 6.3 Mediciones

Fuente: `evidencias/KANE3-55/mediciones-e4-11.md` (clon limpio, commit `c9e7781`). Release; .NET 10.0.15;
Windows NT 10.0.26200; 12 núcleos lógicos; 5 cargas medidas tras una de calentamiento.

| Corrida | Carga mín / mediana / máx (ms) | Asignado por carga (MB) | Retenido por dataset (MB) | Ordenar 4 criterios (ms) |
|---|---|---:|---:|---:|
| IC | 15.7 / 16.1 / 17.4 | 5.34 | 0.03 | 0.3 |
| IE | 24.4 / 24.9 / 25.5 | 8.45 | 0.11 | 1.8 |

Pico del proceso de pruebas (working set): 205.10 MB, con el runner de MSTest incluido; es contexto, no memoria de la
aplicación. Una ejecución anterior en el repositorio de trabajo (mismo equipo) dio IC 14.3 / 14.8 / 15.2 ms
(ordenar 6.1 ms), IE 22.9 / 25.7 / 31.5 ms (ordenar 1.8 ms) y pico de 86.8 MB: los valores varían entre ejecuciones,
sobre todo en la primera operación de cada proceso. La memoria retenida es aproximada (`GC.GetTotalMemory`).

No se demostró ningún problema de rendimiento que obligara a corregir código: la carga síncrona se mantiene.

### 6.4 Clon limpio y publicación

Fuente: `evidencias/KANE3-55/verificacion.log`.

| Paso | Exit code | Duración |
|---|---|---|
| `git clone` (rama `feature/KANE3-55`, commit `c9e7781`) | 0 | 0.4 s |
| `dotnet --version` → 10.0.404 | 0 | 0.2 s |
| `dotnet restore` | 0 | 1.0 s |
| `dotnet build -c Release` (0 advertencias, 0 errores) | 0 | 3.0 s |
| `dotnet test -c Release` (242/242) | 0 | 3.3 s |
| `dotnet publish -r win-x64 --self-contained true` | 0 | 6.7 s |
| Ejecución de la carpeta publicada fuera del repo (equipo de desarrollo) | 0 | — |
| Ejecución en el equipo de defensa | **pendiente** | — |

Publicación: 273 archivos, 117.4 MB; SHA-256 de `CEmestre.Desktop.exe`:
`d28880827fb20a967eab32a5ace51d58a4dbb6bb66867224a2688c0d08ff3f2b`.

Para el equipo de defensa: descomprimir `CEmestre-win-x64.zip` completo y ejecutar `CEmestre.Desktop.exe`, o correr
`Verificar-Publicacion.ps1 -Origen https://github.com/Cotue/CEmestre-Etapa4.git -Rama <rama>` si tiene el SDK.

## 7. Criterios de aceptación

| # | Estado | Evidencia |
|---|---|---|
| 1 | Cumplido | Comandos confirmados (§3.1); dos corridas con parámetros distintos, exit codes 0, `procedencia.json` y `corrida.log` en `tests/fixtures/runs/` |
| 2 | Cumplido | `RealRunTests` en clon limpio; válidas, rechazadas y las tres razones en datos reales; recarga en la GUI publicada (§6.2) |
| 3 | Cumplido | Cantidad, tamaño, tiempo y memoria aproximada medidos sin umbrales (§6.3); ningún problema que corregir |
| 4 | Cumplido en desarrollo; pendiente en equipo de defensa | `verificacion.log` (§6.4) |
| 5 | Cumplido | README, este contrato y §24 del maestro; exportadores sin cambios, por lo que E4-04/E4-05 y sus fixtures no se modifican |

## 8. Divergencias y hallazgos

- El maestro (§8) describía la salida de Prolog como provisional. Las exportaciones reales `1.0` se verifican aquí en
  corridas completas; no cambia el esquema ni la API.
- **Saltos de línea.** La primera verificación en clon limpio dio 241/242: con `core.autocrlf` Git convertía LF/CRLF
  en `tests/fixtures/runs` y los SHA-256 dejaban de coincidir con `procedencia.json`. Se corrigió con
  `tests/fixtures/runs/** -text` en `.gitattributes`; la verificación siguiente dio 242/242. No es un defecto de los
  productores ni del código de C#.
- `scripts/Invoke-Corrida.ps1` no se había incluido en el primer commit de la historia; se agregó en `c5bcad1`.
- El README del repositorio de C no menciona el 4.º argumento `<IC|IE>` del ejecutable. Se documenta aquí y se
  informa al responsable de C; no afecta los datos.

## 9. Limitaciones y siguientes pasos

- La identidad de corrida no se infiere de los datos: se garantiza guardando catálogo y evaluación juntos con su
  procedencia.
- `corridas-e4-11.ps1` contiene las rutas locales de los tres repositorios; en otro equipo hay que ajustarlas.
- Mediciones de un solo equipo; no se fijan umbrales.
- Pendiente: ejecutar la carpeta publicada en el equipo de defensa y anotar el resultado en §6.4.
- Siguiente: E4-14 (KANE3-58), revisión final, merge acordado a `main` y ensayo de defensa.
