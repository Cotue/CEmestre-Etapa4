<#
.SYNOPSIS
    E4-11 (KANE3-55): ejecuta una corrida C -> Racket -> Prolog y conserva procedencia y logs.

.DESCRIPTION
    Cada paso recibe un scriptblock con el comando EXACTO tomado del README de su productor.
    Este script no inventa comandos: los ejecuta en la carpeta indicada y registra, por paso,
    la salida completa, el exit code, la duracion y el SHA-256 de las entradas y salidas.

    Resultado en data/runs/<Nombre>/ (ignorado por Git):
        catalogo.json      salida de C (catalogo 3.0)
        combinaciones.json salida de Racket
        evaluacion.json    salida de Prolog (evaluacion 1.0)
        entradas/          copia de TSV, historial, preferencias, politica
        corrida.log        salida de consola de los tres pasos
        procedencia.json   comandos, exit codes, duraciones, hashes, versiones y commits

    Con -GuardarComoFixture copia la carpeta a tests/fixtures/runs/<Nombre>/ para que
    RealRunTests la verifique y la mida.

    Compatible con Windows PowerShell 5.1 y PowerShell 7. El archivo es ASCII a proposito.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [ValidatePattern('^[a-z0-9][a-z0-9-]*$')] [string] $Nombre,
    [string] $Parametros = '',

    [Parameter(Mandatory)] [string] $DirC,
    [Parameter(Mandatory)] [scriptblock] $PasoC,
    [Parameter(Mandatory)] [string] $SalidaC,

    [Parameter(Mandatory)] [string] $DirRacket,
    [Parameter(Mandatory)] [scriptblock] $PasoRacket,
    [Parameter(Mandatory)] [string] $SalidaRacket,

    [Parameter(Mandatory)] [string] $DirProlog,
    [Parameter(Mandatory)] [scriptblock] $PasoProlog,
    [Parameter(Mandatory)] [string] $SalidaProlog,

    [string[]] $Entradas = @(),
    [hashtable] $Versiones = @{},
    [switch] $GuardarComoFixture
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$repo = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$runDir = Join-Path $repo (Join-Path 'data\runs' $Nombre)
if (Test-Path $runDir) {
    throw "Ya existe $runDir. Use otro -Nombre o borre esa carpeta si la corrida anterior no sirve."
}
New-Item -ItemType Directory -Path (Join-Path $runDir 'entradas') -Force | Out-Null
$log = Join-Path $runDir 'corrida.log'

function Write-Log([string] $Texto) {
    Write-Host $Texto
    Add-Content -Path $log -Value $Texto -Encoding UTF8
}

function Resolve-Under([string] $Base, [string] $Ruta) {
    if ([IO.Path]::IsPathRooted($Ruta)) { return $Ruta }
    return (Join-Path $Base $Ruta)
}

function Get-FileInfoRecord([string] $Ruta, [string] $Copia) {
    $item = Get-Item -LiteralPath $Ruta
    return [ordered]@{
        original = $item.FullName
        archivo  = $Copia
        bytes    = $item.Length
        sha256   = (Get-FileHash -LiteralPath $item.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
    }
}

function Get-GitCommit([string] $Dir) {
    $prev = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    try {
        $commit = & git -C $Dir rev-parse HEAD 2>$null
        if ($LASTEXITCODE -ne 0) { return $null }
        $dirty = & git -C $Dir status --porcelain 2>$null
        return [ordered]@{ commit = "$commit".Trim(); cambiosSinCommit = [bool]$dirty }
    } catch {
        return $null
    } finally {
        $ErrorActionPreference = $prev
    }
}

function Invoke-Paso([string] $Etapa, [string] $Directorio, [scriptblock] $Accion, [string] $Salida, [string] $Copia) {
    $Directorio = (Resolve-Path $Directorio).Path
    $salidaAbs = Resolve-Under $Directorio $Salida
    Write-Log ''
    Write-Log "=== $Etapa"
    Write-Log "Directorio: $Directorio"
    Write-Log "Comando: $($Accion.ToString().Trim())"

    $inicio = Get-Date
    $sw = [Diagnostics.Stopwatch]::StartNew()
    $codigo = $null
    $prev = $ErrorActionPreference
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
    Write-Log ("Exit code: {0}; duracion: {1:N0} ms" -f $codigo, $sw.Elapsed.TotalMilliseconds)

    if ($codigo -ne 0) { throw "$Etapa termino con exit code $codigo. Ver $log" }
    if (-not (Test-Path -LiteralPath $salidaAbs)) { throw "$Etapa no produjo $salidaAbs" }
    if ((Get-Item -LiteralPath $salidaAbs).LastWriteTime -lt $inicio.AddSeconds(-2)) {
        throw "$Etapa no regenero $salidaAbs (fecha anterior al inicio del paso). No se usa un archivo viejo."
    }

    Copy-Item -LiteralPath $salidaAbs -Destination (Join-Path $runDir $Copia)
    return [ordered]@{
        etapa      = $Etapa
        directorio = $Directorio
        comando    = $Accion.ToString().Trim()
        git        = Get-GitCommit $Directorio
        inicio     = $inicio.ToString('o')
        exitCode   = $codigo
        duracionMs = [math]::Round($sw.Elapsed.TotalMilliseconds, 1)
        salida     = Get-FileInfoRecord $salidaAbs $Copia
    }
}

$fechaInicio = Get-Date
Write-Log "Corrida E4-11: $Nombre"
Write-Log "Parametros: $Parametros"
Write-Log "Inicio: $($fechaInicio.ToString('o')) en $env:COMPUTERNAME"

$versiones = [ordered]@{}
foreach ($clave in ($Versiones.Keys | Sort-Object)) {
    $prev = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    try {
        $texto = (& $Versiones[$clave] 2>&1 | ForEach-Object { $_.ToString() }) -join ' | '
    } catch {
        $texto = 'no disponible: ' + $_.Exception.Message
    } finally {
        $ErrorActionPreference = $prev
    }
    $versiones[$clave] = $texto
    Write-Log "Version $clave : $texto"
}

$registroEntradas = @()
foreach ($entrada in $Entradas) {
    $abs = (Resolve-Path $entrada).Path
    $nombreCopia = Join-Path 'entradas' (Split-Path $abs -Leaf)
    Copy-Item -LiteralPath $abs -Destination (Join-Path $runDir $nombreCopia)
    $registroEntradas += Get-FileInfoRecord $abs ($nombreCopia -replace '\\', '/')
}

$pasos = @()
$pasos += Invoke-Paso 'C (catalogo)'     $DirC      $PasoC      $SalidaC      'catalogo.json'
$pasos += Invoke-Paso 'Racket (generar)' $DirRacket $PasoRacket $SalidaRacket 'combinaciones.json'
$pasos += Invoke-Paso 'Prolog (evaluar)' $DirProlog $PasoProlog $SalidaProlog 'evaluacion.json'

$fechaFin = Get-Date
$procedencia = [ordered]@{
    corrida     = $Nombre
    parametros  = $Parametros
    equipo      = $env:COMPUTERNAME
    sistema     = [Environment]::OSVersion.VersionString
    fechaInicio = $fechaInicio.ToString('o')
    fechaFin    = $fechaFin.ToString('o')
    versiones   = $versiones
    entradas    = @($registroEntradas)
    pasos       = @($pasos)
}
$procedencia | ConvertTo-Json -Depth 8 | Set-Content -Path (Join-Path $runDir 'procedencia.json') -Encoding UTF8
Write-Log ''
Write-Log "Corrida completa en $runDir"

if ($GuardarComoFixture) {
    $fixtureDir = Join-Path $repo (Join-Path 'tests\fixtures\runs' $Nombre)
    if (Test-Path $fixtureDir) { throw "Ya existe $fixtureDir" }
    New-Item -ItemType Directory -Path (Split-Path $fixtureDir -Parent) -Force | Out-Null
    Copy-Item -LiteralPath $runDir -Destination $fixtureDir -Recurse
    Write-Host "Copiada como fixture versionable: $fixtureDir"
}
