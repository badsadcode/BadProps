# Makes the workstations for a game that colours the wood itself (docs/prop-types.md, "Woods" and "Workstations").
#   powershell -File examples/stations.ps1 [-Look rustic|stylized] [-Out folder]
param([ValidateSet('neat', 'rustic', 'stylized')][string]$Look = 'neat', [string]$Out = (Join-Path $PSScriptRoot "../out/$(if ($Look -eq 'neat') { 'stations' } else { $Look })"))
$ErrorActionPreference = 'Stop'
dotnet build (Join-Path $PSScriptRoot '../src/BadProps.Cli') -c Release -v q --nologo -maxcpucount:4
if ($LASTEXITCODE) { exit $LASTEXITCODE }
$tool = Join-Path $PSScriptRoot '../src/BadProps.Cli/bin/Release/net10.0/badprops.dll'

# The heights of tables with something on them are higher than their tops.
$pieces = @(
    'carpenter_bench --size 1.8,0.88,0.7', 'kitchen_table --size 1.5,0.96,0.7 --food greens', 'cooking_pot --size 1.1,1.4,1.1 --legs wood --inside stew', 'butcher_block --size 1,1.62,0.7', 'hide_frame --size 1.5,1.7,0.5 --hide raw',
    'tanning_vat --liquid tan', 'loom --cloth undyed', 'quern', 'smoking_rack --food fish', 'tailor_table --cloth undyed',
    'shaving_horse', 'pole_lathe', 'potters_wheel --clay pot', 'butter_churn', 'brewing_tub --inside ale', 'cheese_press',
    'trade_counter', 'scales', 'fishing_rod --kind wood', 'bait_bucket --bait worms')
foreach ($piece in $pieces) {
    dotnet $tool make @($piece -split ' ') --wood raw --wear 0 --look $Look --shared --out $Out | Out-Null
    if ($LASTEXITCODE) { throw "$piece failed" }
}
Remove-Item (Join-Path $Out '*_collision.glb')
