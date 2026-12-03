<#
    E4-11 (KANE3-55): corridas reales C -> Racket -> Prolog.
    Comandos tomados de los repos de cada productor:
      C:      mingw32-make clean; mingw32-make; ./cemestre.exe <tsv> <historial> <salida.json> <plan IC|IE>
      Racket: racket src/main.rkt <catalogo.json> <preferencias.json> <salida.json>
      Prolog: swipl -q -s src/main.pl -- <combinaciones.json> <politica.pl> <salida.json>

    Sin parametros: las dos corridas de evidencia (IC e IE) y las guarda como fixtures.
      powershell -ExecutionPolicy Bypass -File scripts\corridas-e4-11.ps1

    Con parametros: una corrida a la medida (por ejemplo en la defensa).
      powershell -ExecutionPolicy Bypass -File scripts\corridas-e4-11.ps1 -Etiqueta otra-politica -Plan IC `
          -Tsv data/clean/compu_V3.tsv -Preferencias tests/fixtures/preferences/preferencias_ic.json `
          -Historial C:\ruta\otro_historial.txt -Politica C:\ruta\politica_50.pl

    Rutas relativas: -Tsv y -Historial respecto al repo de C, -Preferencias respecto al de Racket,
    -Politica respecto al de Prolog. Tambien se aceptan rutas absolutas.
#>
param(
    [ValidatePattern('^[a-z0-9][a-z0-9-]*$')] [string] $Etiqueta = 'custom',
    [ValidateSet('IC', 'IE')] [string] $Plan = 'IC',
    [string] $Tsv = '',
    [string] $Preferencias = '',
    [string] $Historial = 'data/historiales/historial.txt',
    [string] $Politica = 'data/policy/politica.pl',
    [switch] $Fixture
)
$ErrorActionPreference = 'Stop'

$RepoC      = 'C:\Users\yoelr\OneDrive\Documentos\GitHub\Paradogmas'
$RepoRacket = 'C:\Users\yoelr\OneDrive\Documentos\GitHub\ParadogmasRKT'
$RepoProlog = 'C:\Users\yoelr\OneDrive\Documentos\GitHub\ParadogmasPL'
$Fecha      = Get-Date -Format 'yyyyMMdd-HHmm'

function Get-Absoluta([string] $Base, [string] $Ruta) {
    if ([IO.Path]::IsPathRooted($Ruta)) { $abs = $Ruta } else { $abs = Join-Path $Base $Ruta }
    if (-not (Test-Path -LiteralPath $abs)) { throw "No existe: $abs" }
    return (Resolve-Path -LiteralPath $abs).Path
}

function New-Corrida([string] $Nombre, [string] $CodigoPlan, [string] $TsvRuta, [string] $PrefsRuta, [string] $HistRuta, [string] $PolRuta) {
    $tsvAbs   = Get-Absoluta $RepoC      $TsvRuta
    $histAbs  = Get-Absoluta $RepoC      $HistRuta
    $prefsAbs = Get-Absoluta $RepoRacket $PrefsRuta
    $polAbs   = Get-Absoluta $RepoProlog $PolRuta
    $historialTexto = ((Get-Content -LiteralPath $histAbs) -join ' ').Trim()

    $salidaC      = "salida_e4_11_$Nombre.json"
    $salidaRacket = "combinaciones_e4_11_$Nombre.json"
    $salidaProlog = "data/output/evaluacion_e4_11_$Nombre.json"
    return @{
        Nombre        = "$Nombre-$Fecha"
        Parametros    = "Plan $CodigoPlan; TSV $tsvAbs; preferencias $prefsAbs; historial $histAbs ($historialTexto); politica $polAbs"
        ComandoC      = "mingw32-make clean; if (`$LASTEXITCODE -eq 0) { mingw32-make }; if (`$LASTEXITCODE -eq 0) { .\cemestre.exe `"$tsvAbs`" `"$histAbs`" $salidaC $CodigoPlan }"
        SalidaC       = $salidaC
        ComandoRacket = "racket src/main.rkt `"$RepoC\$salidaC`" `"$prefsAbs`" $salidaRacket"
        SalidaRacket  = $salidaRacket
        ComandoProlog = "swipl -q -s src/main.pl -- `"$RepoRacket\$salidaRacket`" `"$polAbs`" $salidaProlog"
        SalidaProlog  = $salidaProlog
        Entradas      = @($tsvAbs, $histAbs, $prefsAbs, $polAbs)
    }
}

if ($Tsv -eq '') {
    $corridas = @(
        (New-Corrida 'ic' 'IC' 'data/clean/compu_V3.tsv'   'tests/fixtures/preferences/preferencias_ic.json' $Historial $Politica),
        (New-Corrida 'ie' 'IE' 'data/clean/electro_V3.tsv' 'tests/fixtures/preferences/preferencias_ie.json' $Historial $Politica)
    )
    $guardar = $true
} else {
    if ($Preferencias -eq '') { throw 'Con -Tsv tambien hay que indicar -Preferencias.' }
    $corridas = @( (New-Corrida $Etiqueta $Plan $Tsv $Preferencias $Historial $Politica) )
    $guardar = [bool]$Fixture
}

$versiones = @{
    racket = { racket --version }
    swipl  = { swipl --version }
    gcc    = { gcc --version | Select-Object -First 1 }
    make   = { mingw32-make --version | Select-Object -First 1 }
}

foreach ($c in $corridas) {
    & (Join-Path $PSScriptRoot 'Invoke-Corrida.ps1') `
        -Nombre $c.Nombre -Parametros $c.Parametros `
        -DirC $RepoC -PasoC ([scriptblock]::Create($c.ComandoC)) -SalidaC $c.SalidaC `
        -DirRacket $RepoRacket -PasoRacket ([scriptblock]::Create($c.ComandoRacket)) -SalidaRacket $c.SalidaRacket `
        -DirProlog $RepoProlog -PasoProlog ([scriptblock]::Create($c.ComandoProlog)) -SalidaProlog $c.SalidaProlog `
        -Entradas $c.Entradas -Versiones $versiones -GuardarComoFixture:$guardar
}

Write-Host ''
Write-Host 'Listo. Archivos para abrir en la app: data\runs\<corrida>\catalogo.json y evaluacion.json'
Write-Host 'Prueba: dotnet test CEmestre.sln -c Release --filter "FullyQualifiedName~RealRunTests"'
