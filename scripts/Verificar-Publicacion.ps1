<#
    E4-11 (KANE3-55): clon limpio, restore/build/test Release, publicacion self-contained win-x64
    y ejecucion de la carpeta publicada fuera del repositorio. Registra comandos y exit codes.
    Solo usa lo que esta en commits.
    Uso:
      powershell -ExecutionPolicy Bypass -File scripts\Verificar-Publicacion.ps1 -Rama feature/KANE3-55
      powershell -ExecutionPolicy Bypass -File scripts\Verificar-Publicacion.ps1 -Origen https://github.com/<owner>/<repo>.git -Rama main
#>
[CmdletBinding()]
param(
    [string] $Origen = '',
    [Parameter(Mandatory)] [string] $Rama,
    [string] $Destino = (Join-Path ([IO.Path]::GetTempPath()) ('cemestre-e4-11-' + (Get-Date -Format 'yyyyMMdd-HHmmss'))),
    [switch] $SinAbrir
)

Set-StrictMode -Version Latest
if ($Origen -eq '') { $Origen = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path }
$ErrorActionPreference = 'Stop'

if (Test-Path $Destino) { throw "Ya existe $Destino; indique otro -Destino." }
New-Item -ItemType Directory -Path $Destino | Out-Null
$log = Join-Path $Destino 'verificacion.log'
$clon = Join-Path $Destino 'clon'
$publicacion = Join-Path $Destino 'CEmestre-win-x64'
$resumen = New-Object System.Collections.Generic.List[string]

function Write-Log([string] $Texto) {
    Write-Host $Texto
    Add-Content -Path $log -Value $Texto -Encoding UTF8
}

function Invoke-Paso([string] $Titulo, [string] $Directorio, [scriptblock] $Accion) {
    Write-Log ''
    Write-Log "=== $Titulo"
    Write-Log "Directorio: $Directorio"
    Write-Log "Comando: $($Accion.ToString().Trim())"
    $sw = [Diagnostics.Stopwatch]::StartNew()
    $prev = $ErrorActionPreference
    $codigo = $null
    Push-Location $Directorio
    try {
        $ErrorActionPreference = 'Continue'
        $global:LASTEXITCODE = 0
        & $Accion 2>&1 | ForEach-Object { Write-Log ("  " + $_.ToString()) }
        $codigo = $global:LASTEXITCODE
    } catch {
        Write-Log ("  EXCEPCION: " + $_.Exception.Message)
        $codigo = -1
    } finally {
        $ErrorActionPreference = $prev
        Pop-Location
        $sw.Stop()
    }
    $linea = "{0}: exit code {1} ({2:N1} s)" -f $Titulo, $codigo, $sw.Elapsed.TotalSeconds
    Write-Log $linea
    $resumen.Add($linea)
    if ($codigo -ne 0) {
        Write-Log "FALLO. Revise $log"
        throw $linea
    }
}

Write-Log "Verificacion E4-11 de publicacion"
Write-Log "Inicio: $((Get-Date).ToString('o')) en $env:COMPUTERNAME ($([Environment]::OSVersion.VersionString))"
Write-Log "Origen: $Origen  Rama: $Rama"

Invoke-Paso 'git clone' $Destino { git clone --branch $Rama --single-branch $Origen $clon }
Invoke-Paso 'git log -1' $clon { git log -1 --format='%H %an %ad %s' }
Invoke-Paso 'dotnet --version' $clon { dotnet --version }
Invoke-Paso 'dotnet restore' $clon { dotnet restore CEmestre.sln }
Invoke-Paso 'dotnet build Release' $clon { dotnet build CEmestre.sln -c Release --no-restore }
Invoke-Paso 'dotnet test Release' $clon { dotnet test CEmestre.sln -c Release --no-build }
Invoke-Paso 'dotnet publish win-x64 self-contained' $clon {
    dotnet publish src/CEmestre.Desktop/CEmestre.Desktop.csproj -c Release -r win-x64 --self-contained true -o artifacts/publish/win-x64
}

$reporte = Get-ChildItem -Path (Join-Path $clon 'tests') -Recurse -Filter 'mediciones-e4-11.md' -ErrorAction SilentlyContinue |
    Where-Object { $_.FullName -like '*\bin\Release\*' } | Select-Object -First 1
if ($reporte) {
    Copy-Item -LiteralPath $reporte.FullName -Destination (Join-Path $Destino 'mediciones-e4-11.md')
    Write-Log "Reporte de mediciones copiado: $(Join-Path $Destino 'mediciones-e4-11.md')"
}

Copy-Item -LiteralPath (Join-Path $clon 'artifacts\publish\win-x64') -Destination $publicacion -Recurse
$exe = Join-Path $publicacion 'CEmestre.Desktop.exe'
if (-not (Test-Path -LiteralPath $exe)) { throw "No se encontro $exe en la publicacion." }

$archivos = Get-ChildItem -LiteralPath $publicacion -Recurse -File
$mb = ($archivos | Measure-Object -Property Length -Sum).Sum / 1MB
$hash = (Get-FileHash -LiteralPath $exe -Algorithm SHA256).Hash.ToLowerInvariant()
Write-Log ''
Write-Log ("Publicacion fuera del repo: {0}" -f $publicacion)
Write-Log ("Archivos: {0}; tamano total: {1:N1} MB; SHA-256 del exe: {2}" -f $archivos.Count, $mb, $hash)
Compress-Archive -Path (Join-Path $publicacion '*') -DestinationPath (Join-Path $Destino 'CEmestre-win-x64.zip')
Write-Log "Zip para el equipo de defensa: $(Join-Path $Destino 'CEmestre-win-x64.zip')"

if (-not $SinAbrir) {
    Write-Log ''
    Write-Log '=== Ejecucion de la carpeta publicada (fuera del repo)'
    $proceso = Start-Process -FilePath $exe -WorkingDirectory $publicacion -PassThru
    Start-Sleep -Seconds 5
    if ($proceso.HasExited) {
        $linea = "Ejecucion: el proceso termino antes de 5 s con exit code $($proceso.ExitCode)"
        Write-Log $linea
        $resumen.Add($linea)
        throw $linea
    }
    $linea = "Ejecucion: ventana iniciada (PID $($proceso.Id)). Probar carga con data\runs y cerrar la ventana."
    Write-Log $linea
    $resumen.Add($linea)
    $proceso.WaitForExit()
    $linea = "Ejecucion: ventana cerrada por el usuario, exit code $($proceso.ExitCode)"
    Write-Log $linea
    $resumen.Add($linea)
}

Write-Log ''
Write-Log '=== Resumen'
foreach ($r in $resumen) { Write-Log $r }
Write-Log "Todo en: $Destino"
