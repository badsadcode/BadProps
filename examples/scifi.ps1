# Makes an outpost of the sci-fi era, with the texture that all of it shares.
#   powershell -File examples/scifi.ps1 [-Look neat|rustic] [-Color white] [-Accent orange] [-Out folder]
param([ValidateSet('neat', 'rustic', 'stylized')][string]$Look = 'rustic', [string]$Color = 'white', [string]$Accent = 'orange', [string]$Out = (Join-Path $PSScriptRoot "../out/scifi_$Look"))
$ErrorActionPreference = 'Stop'
dotnet build (Join-Path $PSScriptRoot '../src/BadProps.Cli') -c Release -v q --nologo -maxcpucount:4
if ($LASTEXITCODE) { exit $LASTEXITCODE }
$tool = Join-Path $PSScriptRoot '../src/BadProps.Cli/bin/Release/net10.0/badprops.dll'

$pieces = @(
    # Walls
    'scifi_wall --piece solid', 'scifi_wall --name scifi_wall_sign --piece solid --label yes', 'scifi_wall --name scifi_wall_low --piece solid --size 4.9,1.6,0.7', 'scifi_wall --name scifi_wall_high --piece solid --size 4.9,3.4,0.7', 'scifi_wall --name scifi_wall_gate --piece gate', 'scifi_wall --name scifi_wall_breach --piece breach',
    'scifi_wall_corner --piece corner', 'scifi_wall_corner --name scifi_wall_end --piece end', 'scifi_wall_corner --name scifi_wall_between --piece between', 'scifi_wall_corner --name scifi_wall_crossing --piece crossing', 'scifi_wall_corner --name scifi_wall_corner_low --piece corner --size 0.7,1.6,0.7', 'scifi_wall_corner --name scifi_wall_corner_high --piece corner --size 0.7,3.4,0.7',
    'scifi_barrier --kind solid', 'scifi_barrier --name scifi_barrier_folding --kind folding', 'scifi_container --kind closed', 'scifi_container --name scifi_container_passage --kind passage',
    # What the base is about
    'command_post', 'ammo_station', 'beacon_mast', 'boundary_light', 'scifi_generator', 'floodlight', 'turret_base',
    # Buildings
    'habitat_module', 'habitat_module --name habitat_module_right --ends right', 'habitat_module --name habitat_module_left --ends left', 'habitat_module --name habitat_module_through --ends through', 'watchtower', 'watchtower --name watchtower_open --roof no --size 3,5.5,3',
    # In between
    'landing_pad_light', 'antenna_dish', 'sensor_pole', 'cable_run', 'cable_run_corner', 'pipe_run --valve none', 'pipe_run --name pipe_run_valve --valve wheel', 'pipe_run_corner', 'fuel_cell_rack', 'fuel_cell_rack --name fuel_cell_rack_empty --cells 0',
    # Crates and things to pick up
    'weapon_crate', 'medical_crate', 'grenade_crate', 'grenade_crate --name grenade_crate_empty --grenades 0', 'ammo_box', 'supply_pod', 'supply_pod --name supply_pod_open --open 1',
    'data_core', 'sample_canister', 'sample_canister --name sample_canister_red --sample red', 'fuel_cell', 'explosive_barrel', 'demolition_charge',
    # Inside ships
    'bunk', 'trooper_locker', 'trooper_locker --name trooper_locker_double --size 1.12,1.95,0.5', 'scifi_weapon_rack', 'mess_table', 'mess_table --name mess_table_bare --stools no --size 1.8,0.75,0.8', 'vending_machine',
    'crash_seat', 'briefing_table', 'wall_console', 'chair_swivel', 'clone_tank', 'clone_tank --name clone_tank_empty --clone no', 'medical_bed',
    'cargo_net', 'tool_cart', 'fire_extinguisher', 'ceiling_light', 'ceiling_light --name ceiling_light_red --light red', 'floor_grate', 'wall_pipes',
    # Out on the planets
    'crash_debris', 'crash_debris --name crash_debris_strut --kind strut', 'crash_debris --name crash_debris_engine --kind engine', 'dead_trooper_gear', 'supply_parachute', 'supply_parachute --name supply_parachute_open --state open --size 6,7,6',
    'survey_marker', 'drill_rig', 'weather_station', 'probe', 'field_tent_scifi', 'field_tent_scifi --name field_tent_scifi_open --open 1', 'camp_light', 'camp_light --name camp_light_white --light white',
    'cargo_sled', 'cargo_sled --name cargo_sled_empty --load no', 'portable_bridge',
    # For whoever arrives from orbit
    'drop_pod', 'drop_pod --name drop_pod_open --open 1',
    # Down in a mine. Supports are made for the width and height of a gallery; these are for the usual one and a wide one.
    'scifi_mine_support', 'scifi_mine_support --name scifi_mine_support_bent --state bent', 'scifi_mine_support --name scifi_mine_support_broken --state broken',
    'scifi_mine_support --name scifi_mine_arch --shape arch', 'scifi_mine_support --name scifi_mine_arch_bent --shape arch --state bent', 'scifi_mine_support --name scifi_mine_arch_broken --shape arch --state broken',
    'scifi_mine_support --name scifi_mine_support_wide --size 6,4,0.3', 'scifi_mine_support --name scifi_mine_arch_wide --shape arch --size 6,4,0.3', 'scifi_mine_junction',
    'wall_lamp', 'wall_lamp --name wall_lamp_red --light red', 'cage_lamp', 'cage_lamp --name cage_lamp_amber --light amber', 'work_light',
    'scifi_mine_rails', 'scifi_mine_rails --name scifi_mine_rails_short --size 1,0.12,1.2', 'scifi_mine_rails_curve --side right', 'scifi_mine_rails_curve --name scifi_mine_rails_curve_left --side left',
    'scifi_mine_rails_switch --side right', 'scifi_mine_rails_switch --name scifi_mine_rails_switch_left --side left', 'scifi_mine_rails_end',
    'scifi_mine_cart --state standing --load empty', 'scifi_mine_cart --name scifi_mine_cart_rock --state standing --load rock', 'scifi_mine_cart --name scifi_mine_cart_iron --state standing --load iron', 'scifi_mine_cart --name scifi_mine_cart_crystal --state standing --load crystal',
    'scifi_mine_cart --name scifi_mine_cart_tipped --state tipped --load rock --size 1.7,1.1,1.6', 'scifi_mine_cart --name scifi_mine_cart_tipped_empty --state tipped --load empty --size 1.7,1.1,1.6',
    'scifi_ladder', 'scifi_ladder --name scifi_ladder_short --size 0.84,1.2,0.24', 'scifi_ladder --name scifi_ladder_head --piece head --size 0.84,1.1,0.7',
    'mine_lift', 'mine_lift --name mine_lift_small --size 2.2,2.7,2.2', 'mine_lift --name mine_lift_open --open 1', 'mine_lift --name mine_lift_two_gates --gates two', 'mine_headframe', 'mine_portal', 'mine_portal --name mine_portal_sign --label yes',
    'scifi_railing', 'scifi_railing --name scifi_railing_short --size 1,1.1,0.14', 'scifi_railing --name scifi_railing_gate --piece gate',
    'mine_drill', 'ore_conveyor --load empty', 'ore_conveyor --name ore_conveyor_iron --load iron', 'ore_conveyor --name ore_conveyor_end --piece end --load empty', 'ore_conveyor_ramp --load empty', 'ore_conveyor_ramp --name ore_conveyor_ramp_iron --load iron',
    'ore_crusher --load empty', 'ore_crusher --name ore_crusher_iron --load iron', 'scifi_pump', 'mine_fan', 'mine_duct', 'mine_duct --name mine_duct_bend --piece bend --size 1.2,1,1.2', 'mine_duct --name mine_duct_torn --piece torn',
    'cable_drum --cable full', 'cable_drum --name cable_drum_lying --state lying --cable half --size 1.3,0.9,1.3')
foreach ($piece in $pieces) {
    dotnet $tool make @($piece -split ' ') --look $Look --wear 0.45 --color $Color --accent $Accent --shared --out $Out | Out-Null
    if ($LASTEXITCODE) { throw "$piece failed" }
}
# The one from before the outposts has no owner.
dotnet $tool make supply_case --look $Look --wear 0.45 --shared --out $Out | Out-Null
