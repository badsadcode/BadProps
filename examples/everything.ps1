# Exports one of every type there is, in one look, with the shared texture.
#   powershell -File examples/everything.ps1 [-Look rustic|stylized] [-Out folder]
param([ValidateSet('neat', 'rustic', 'stylized')][string]$Look = 'neat', [string]$Out = (Join-Path $PSScriptRoot "../out/everything_$Look"))
$ErrorActionPreference = 'Stop'
dotnet build (Join-Path $PSScriptRoot '../src/BadProps.Cli') -c Release -v q --nologo -maxcpucount:4
if ($LASTEXITCODE) { exit $LASTEXITCODE }
$tool = Join-Path $PSScriptRoot '../src/BadProps.Cli/bin/Release/net10.0/badprops.dll'

$types = dotnet $tool list | Where-Object { $_ -match '^  ([a-z_]+)' } | ForEach-Object { $Matches[1] }
foreach ($type in $types) {
    dotnet $tool make $type --look $Look --shared --out $Out | Out-Null
    if ($LASTEXITCODE) { throw "$type failed" }
}
"$(@($types).Count) props in $Out"
