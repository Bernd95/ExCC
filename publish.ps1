$ErrorActionPreference = 'Stop'

$projectPath = Join-Path $PSScriptRoot 'src\ExCC.csproj'
$outputPath = Join-Path $PSScriptRoot 'dist\win-x64'

& dotnet publish $projectPath `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:IncludeAllContentForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true `
    -p:DebugType=None `
    -o $outputPath

if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

$executablePath = Join-Path $outputPath 'ExCC.exe'
$archivePath = Join-Path $outputPath 'ExCC-win-x64.zip'

if (-not (Test-Path -LiteralPath $executablePath -PathType Leaf)) {
    throw "The published executable was not found: $executablePath"
}

Compress-Archive `
    -LiteralPath $executablePath `
    -DestinationPath $archivePath `
    -CompressionLevel Optimal `
    -Force

Write-Output "Created release archive: $archivePath"
