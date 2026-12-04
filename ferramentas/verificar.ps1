<#
.SYNOPSIS
    Verificação local equivalente ao CI: build Release, testes, executável único e abertura do .exe.

.DESCRIPTION
    Use antes de cada commit enquanto o GitHub Actions estiver indisponível.
    Compatível com Windows PowerShell 5.1.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File ferramentas\verificar.ps1
#>
param(
    # Pula a etapa que abre a janela (útil em sessões sem interface).
    [switch] $SemAbrirJanela
)

$ErrorActionPreference = 'Stop'
$raiz = Split-Path -Parent $PSScriptRoot
$solucao = Join-Path $raiz 'CalculadoraViagem.sln'
$saida = Join-Path $raiz 'src\CalculadoraViagem.App\bin\Release\net48'

function Write-Etapa([string] $texto) { Write-Host "`n== $texto" -ForegroundColor Cyan }
function Stop-ComErro([string] $texto) { Write-Host "FALHA: $texto" -ForegroundColor Red; exit 1 }

Write-Etapa 'Compilando (Release)'
dotnet build $solucao -c Release -nologo -warnaserror
if ($LASTEXITCODE -ne 0) { Stop-ComErro 'build com erros ou avisos' }

Write-Etapa 'Testes'
dotnet test $solucao -c Release --no-build -nologo
if ($LASTEXITCODE -ne 0) { Stop-ComErro 'testes falharam' }

Write-Etapa 'Executável único'
$exe = Join-Path $saida 'CalculadoraViagem.exe'
if (-not (Test-Path $exe)) { Stop-ComErro 'CalculadoraViagem.exe não foi gerado' }
$dlls = @(Get-ChildItem $saida -Filter *.dll)
if ($dlls.Count -gt 0) { Stop-ComErro ("DLLs fora do .exe: " + ($dlls.Name -join ', ')) }
Write-Host ("CalculadoraViagem.exe: {0:N0} KB, sem DLLs" -f ((Get-Item $exe).Length / 1KB))

if (-not $SemAbrirJanela) {
    Write-Etapa 'Abrindo o .exe sozinho numa pasta vazia'
    $tmp = Join-Path $env:TEMP ('calc-verificacao-' + [guid]::NewGuid().ToString('N'))
    New-Item -ItemType Directory $tmp | Out-Null
    try {
        Copy-Item $exe $tmp
        # Modo portátil: os dados de teste ficam na pasta temporária, não em %AppData%
        Set-Content (Join-Path $tmp 'portable.flag') '' -Encoding Ascii
        $config = Join-Path $tmp 'dados\config.json'
        $processo = Start-Process (Join-Path $tmp 'CalculadoraViagem.exe') -PassThru
        Start-Sleep -Seconds 4
        $processo.Refresh()
        if ($processo.HasExited) { Stop-ComErro "o programa fechou sozinho (código $($processo.ExitCode))" }
        if ($processo.MainWindowTitle -notlike 'Calculadora de Custos de Viagem*') {
            Stop-ComErro "título inesperado: '$($processo.MainWindowTitle)'"
        }
        Write-Host "Janela aberta: $($processo.MainWindowTitle)"
        if (-not (Test-Path $config)) { Stop-ComErro 'config.json não foi criado na primeira execução' }
        Write-Host 'Configuração criada com a frota pré-cadastrada'
        $processo.CloseMainWindow() | Out-Null
        Start-Sleep -Seconds 1
        if (-not $processo.HasExited) { $processo.Kill() }
    }
    finally {
        Remove-Item $tmp -Recurse -Force -ErrorAction SilentlyContinue
    }
}

Write-Host "`nAPROVADO" -ForegroundColor Green
