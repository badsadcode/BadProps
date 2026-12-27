# Makes everything a sawyer and a joiner need, for a game that colours the wood itself (docs/prop-types.md, "Woods").
#   powershell -File examples/woodwork.ps1 [-Look rustic|stylized] [-Out folder]
param([ValidateSet('neat', 'rustic', 'stylized')][string]$Look = 'neat', [string]$Out = (Join-Path $PSScriptRoot "../out/$(if ($Look -eq 'neat') { 'woodwork' } else { $Look })"))
$ErrorActionPreference = 'Stop'
dotnet build (Join-Path $PSScriptRoot '../src/BadProps.Cli') -c Release -v q --nologo -maxcpucount:4
if ($LASTEXITCODE) { exit $LASTEXITCODE }
$tool = Join-Path $PSScriptRoot '../src/BadProps.Cli/bin/Release/net10.0/badprops.dll'

function Export-Piece([string]$Name, [string]$Arguments) {
    dotnet $tool make @($Arguments -split ' ') --name $Name --look $Look --shared --out $Out | Out-Null
    if ($LASTEXITCODE) { throw "$Name failed" }
}

# These have their own colour.
Export-Piece saw_bench 'saw_bench --size 1.62,0.84,1.05 --wood weathered'
Export-Piece whipsaw 'whipsaw --size 0.2,1.5,0.36 --wood oak --middle'
# The rest is raw wood.
foreach ($i in 1..3) { Export-Piece "plank_$i" "plank --size 2.2,0.035,0.2 --middle --wood raw --wear 0 --seed $i" }
Export-Piece sawdust 'sawdust --size 1,0.2,0.8 --wood raw --wear 0'
Export-Piece workbench 'workbench --size 1.6,0.85,0.7 --tools no --wood raw --wear 0'
Export-Piece chest 'chest --size 1,0.55,0.5 --lid flat --wood raw --wear 0'
Export-Piece bench 'bench --size 1.6,0.45,0.34 --style sawn --wood raw --wear 0'
Export-Piece stool 'stool --style round --wood raw --wear 0'
Export-Piece table 'table --size 1.6,0.75,0.8 --wood raw --wear 0'
Export-Piece shelf 'shelf --goods nothing --wood raw --wear 0'
Export-Piece bed 'bed --style boards --cloth undyed --wood raw --wear 0'
Export-Piece cupboard 'cupboard --style open --filled no --wood raw --wear 0'
Remove-Item (Join-Path $Out '*_collision.glb')
