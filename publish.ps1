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
