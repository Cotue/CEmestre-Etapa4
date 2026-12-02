# Contrato KANE3-46 (E4-01) — Crear infraestructura C# reproducible

## 1. Propósito, alcance y estado real
Crea la solución C# compilable común: tres proyectos con las referencias correctas, una ventana inicial
y un smoke test. Estado: **implementado y verificado en el equipo de un integrante**; falta replicar
en los equipos de los otros dos integrantes y confirmar el diseñador de Visual Studio.

## 2. Archivos creados y dependencias
| Archivo | Descripción |
|---|---|
| `CEmestre.sln` | Solución con los tres proyectos (formato `.sln`) |
| `global.json` | SDK 10.0.404, `rollForward: latestPatch`, `allowPrerelease: false` (KANE3-45) |
| `.gitignore` | Excluye bin, obj, .vs, *.user, TestResults, artifacts, publish, /data/runs/ (KANE3-45) |
| `src/CEmestre.Core/CEmestre.Core.csproj` | Biblioteca de clases, `net10.0` |
| `src/CEmestre.Desktop/CEmestre.Desktop.csproj` | WinForms, `net10.0-windows`, `UseWindowsForms=true`, `OutputType=WinExe` |
| `src/CEmestre.Desktop/Program.cs`, `MainForm.cs`, `MainForm.Designer.cs` | Ventana inicial (Form1 renombrado a MainForm) |
| `tests/CEmestre.Core.Tests/CEmestre.Core.Tests.csproj` | MSTest, `net10.0` |
| `src/CEmestre.Core/CoreInfo.cs`, `tests/CEmestre.Core.Tests/SmokeTests.cs` | Smoke test (eliminados después en KANE3-47) |
| `README.md` | Sección "Etapa 4": requisitos, estructura y comandos |

Referencias de proyecto: **Desktop → Core** y **Tests → Core**, sin otras. Core no referencia Desktop ni Tests.

## 3. Comandos ejecutados
```powershell
dotnet --version   # 10.0.404
dotnet new sln -n CEmestre --format sln
dotnet new classlib -n CEmestre.Core -o src/CEmestre.Core -f net10.0
dotnet new winforms -n CEmestre.Desktop -o src/CEmestre.Desktop -f net10.0
dotnet new mstest -n CEmestre.Core.Tests -o tests/CEmestre.Core.Tests -f net10.0
dotnet sln CEmestre.sln add src/CEmestre.Core/CEmestre.Core.csproj src/CEmestre.Desktop/CEmestre.Desktop.csproj tests/CEmestre.Core.Tests/CEmestre.Core.Tests.csproj
dotnet add src/CEmestre.Desktop/CEmestre.Desktop.csproj reference src/CEmestre.Core/CEmestre.Core.csproj
dotnet add tests/CEmestre.Core.Tests/CEmestre.Core.Tests.csproj reference src/CEmestre.Core/CEmestre.Core.csproj
```
Form1 se renombró a MainForm (archivos y referencias en `.cs`) con PowerShell en lugar del IDE.

## 4. Decisiones
- Smoke test mínimo: `CoreInfo.Name` mostrado por MainForm y verificado por MSTest. Demuestra que Desktop y Tests ven a Core. Se retiró en KANE3-47, cuando las pruebas del dominio pasaron a cubrir esa comprobación.
- Visual Studio Community 2026 **estable** en lugar de Insiders (ver ContratoKANE3-45). No se usan características preliminares.
- Convivencia de SDK: la máquina tiene también 11.0.100; `global.json` fija 10.0.404 y se comprobó con `dotnet --version`.
- Ramas por historia `feature/KANE3-XX` con IDs reales del tablero (equivalen a `feature/E4-XX` del maestro).

## 5. Errores y casos límite
- Las plantillas de .NET 10 / MSTest 4 generan advertencias de estilo (MSTEST0037/0032) si se usa `Assert.AreEqual` con `.Count` o asserts constantes; se corrigieron en KANE3-47.
- `dotnet run` no imprime nada en consola: abre la ventana y bloquea la terminal hasta cerrarla.

## 6. Pruebas y evidencia
| Comprobación | Resultado observado |
|---|---|
| `dotnet --version` | 10.0.404 |
| `Select-String` sobre Desktop.csproj | `WinExe`, `net10.0-windows`, `UseWindowsForms=true` |
| `dotnet build CEmestre.sln` | correcto |
| `dotnet test CEmestre.sln` | 1/1 correcta |
| `dotnet run --project src/CEmestre.Desktop/...` | ventana "CEmestre - Etapa 4" con "Core cargado: CEmestre.Core" |
| `git push -u origin feature/KANE3-46` | rama publicada en el remoto |

## 7. Criterios de aceptación
| # | Estado | Evidencia |
|---|---|---|
| 1 | Cumplido | SDK, frameworks y referencias verificados (§2, §6) |
| 2 | Cumplido | restore/build/test correctos y ventana ejecutada en el repo real |
| 3 | Parcial | README y .gitignore listos; **pendiente** confirmar el diseñador de MainForm en VS Community y VS Code sobre la misma solución |
| 4 | Parcial | Repo independiente y remoto activos; **pendiente** que los otros dos integrantes clonen, compilen y prueben; rama de integración por acordar |
| 5 | Parcial | Smoke test y commits subidos; no se cierra hasta verificar los equipos restantes |
TODO ESO CUMPLIDO :)
## 8. Divergencias del maestro
- Visual Studio estable en lugar de Insiders.
- Ramas con ID de Jira (`feature/KANE3-46`) en vez de `feature/E4-01`.
- Renombre de Form1 por PowerShell en lugar del IDE; resultado equivalente.

## 9. Limitaciones y siguientes pasos
- Cada integrante debe ejecutar: `git clone`, `dotnet --version` (10.0.404), `dotnet build CEmestre.sln`, `dotnet test CEmestre.sln` y abrir MainForm en el diseñador; registrar el resultado aquí.
- Acordar la rama `integration/etapa4` y la política de merge (sin merge a main sin autorización).
- La publicación self-contained win-x64 se verifica en E4-11.
