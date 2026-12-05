$ErrorActionPreference = "Stop"

$raiz = Resolve-Path (Join-Path $PSScriptRoot "..")
$versao = "1.0.0-rc.1"
$nomePacote = "CalculadoraViagem-$versao"
$diretorioDist = Join-Path $raiz "dist"
$diretorioPacote = Join-Path $diretorioDist $nomePacote
$arquivoZip = Join-Path $diretorioDist "$nomePacote.zip"

Write-Host "== Empacotando $nomePacote"

$solucao = Join-Path $raiz "CalculadoraViagem.sln"
& dotnet build $solucao -c Release
if ($LASTEXITCODE -ne 0) { throw "Falha no build Release." }

& dotnet test $solucao -c Release --no-build
if ($LASTEXITCODE -ne 0) { throw "Falha nos testes." }

$exeOrigem = Join-Path $raiz "src\CalculadoraViagem.App\bin\Release\net48\CalculadoraViagem.exe"
if (-not (Test-Path $exeOrigem)) { throw "Executável não encontrado: $exeOrigem" }

$dlls = Get-ChildItem (Split-Path $exeOrigem -Parent) -Filter "*.dll" -File
if ($dlls.Count -gt 0) { throw "O executável não é único: foram encontradas DLLs ao lado dele." }

if (Test-Path $diretorioPacote) {
    Remove-Item $diretorioPacote -Recurse -Force
}
New-Item -ItemType Directory -Path $diretorioPacote -Force | Out-Null

Copy-Item $exeOrigem (Join-Path $diretorioPacote "CalculadoraViagem.exe")
Copy-Item (Join-Path $raiz "docs\manual\Manual-do-usuario.html") (Join-Path $diretorioPacote "Manual-do-usuario.html")
Copy-Item (Join-Path $raiz "docs\nota-de-versao-v1.0.0-rc.1.md") (Join-Path $diretorioPacote "LEIA-ME.md")
Copy-Item (Join-Path $raiz "docs\licencas\PDFsharp-MigraDoc-MIT.txt") (Join-Path $diretorioPacote "LICENCA-PDFSHARP-MIGRADOC.txt")

$instalador = Join-Path $raiz "dependencias\NDP48-x86-x64-AllOS-ENU.exe"
if (Test-Path $instalador) {
    Copy-Item $instalador (Join-Path $diretorioPacote "Instalador-NET48.exe")
}

if (Test-Path $arquivoZip) {
    Remove-Item $arquivoZip -Force
}
Compress-Archive -Path (Join-Path $diretorioPacote "*") -DestinationPath $arquivoZip -CompressionLevel Optimal

Write-Host "Pacote criado: $arquivoZip"
