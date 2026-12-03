param([switch]$Visible, [switch]$SinRestaurar)

$ErrorActionPreference = 'Stop'
$taskAnterior = $env:SELENIUM_VISIBLE
$taskCodigo = 1
Push-Location $PSScriptRoot
try {
    if ($Visible) { $env:SELENIUM_VISIBLE = '1' }
    $taskArgumentos = @('test', '.\Tienda.Inventario.Tests\Tienda.Inventario.Tests.csproj',
        '--logger', 'trx;LogFileName=resultados.trx', '--results-directory', $PSScriptRoot)
    if ($SinRestaurar) { $taskArgumentos += '--no-restore' }
    & dotnet @taskArgumentos
    $taskCodigo = $LASTEXITCODE
    Write-Host "Reporte: $(Join-Path $PSScriptRoot 'reporte.html')"
}
finally {
    $env:SELENIUM_VISIBLE = $taskAnterior
    Pop-Location
}
exit $taskCodigo
