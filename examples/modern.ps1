# Makes the props of the modern world, with the texture that all of them share.
#   powershell -File examples/modern.ps1 [-Look neat|rustic|stylized] [-Out folder]
param([ValidateSet('neat', 'rustic', 'stylized')][string]$Look = 'stylized', [string]$Out = (Join-Path $PSScriptRoot "../out/modern_$Look"))
$ErrorActionPreference = 'Stop'
dotnet build (Join-Path $PSScriptRoot '../src/BadProps.Cli') -c Release -v q --nologo -maxcpucount:4
if ($LASTEXITCODE) { exit $LASTEXITCODE }
$tool = Join-Path $PSScriptRoot '../src/BadProps.Cli/bin/Release/net10.0/badprops.dll'

$pieces = @(
    # Cargo
    'oil_drum --name oil_drum_blue --state closed --color blue --label yes', 'oil_drum --name oil_drum_dented --state dented --color red', 'oil_drum --name oil_drum_open --state open --contents empty --color green',
    'shipping_container --name container_20ft --color blue', 'shipping_container --name container_20ft_open --color orange --open 0.7', 'shipping_container --name container_40ft --color green --size 2.44,2.59,12.19',
    'sandbag_wall --shape straight --color sand', 'sandbag_wall --name sandbag_wall_low --shape straight --color sand --size 2,0.55,0.5', 'sandbag_wall --name sandbag_end --shape end --color sand', 'sandbag_corner --color sand',
    'street_lamp --name street_lamp_steel --style steel --color grey', 'street_lamp --name street_lamp_double --style concrete --arms double --size 4.4,8,0.3', 'street_lamp --name street_lamp_old --style old --color green --size 1,4,0.5',
    'plastic_chair --color white', 'plastic_chair --name plastic_chair_stack --color white --size 0.55,1.15,0.55',
    'chain_link_fence --kind panel --post steel --top barbed', 'chain_link_fence --name chain_link_sign --kind panel --post steel --top barbed --label yes', 'chain_link_fence --name chain_link_gate --kind gate --post steel --top barbed --open 0.6',
    'chain_link_fence --name chain_link_cut --kind cut --post steel --top barbed --size 3,2.4,0.3', 'chain_link_corner --post steel --top barbed',
    'plastic_table --color white', 'plastic_drum --color blue', 'drum_pallet --contents fuel', 'pallet', 'pallet --name pallet_stack --size 1.2,0.75,0.8', 'cargo_pallet --load boxes', 'cargo_pallet --name cargo_pallet_film --load film', 'cargo_pallet --name cargo_pallet_sacks --load sacks',
    'shipping_crate --label yes', 'shipping_crate --name shipping_crate_low --size 1.6,0.5,0.8', 'cardboard_boxes --amount pile', 'cardboard_boxes --name cardboard_box --amount one --size 0.5,0.4,0.4', 'plastic_crate --contents empty', 'plastic_crate --name plastic_crate_fruit --contents fruit',
    'jerry_can --kind steel', 'jerry_can --name jerry_can_plastic --kind plastic', 'gas_bottle --kind household', 'gas_bottle --name gas_bottle_welding --kind welding', 'ibc_tank --contents water', 'tarp_pile',
    # Harbour
    'bollard', 'dock_cleat', 'tyre_fender', 'life_ring_post', 'buoy --kind channel', 'buoy --name buoy_net --kind net --size 0.45,0.65,0.45', 'fuel_pump_marine --label yes', 'quay_crane', 'boat_cradle', 'outboard_motor', 'ice_box', 'channel_marker --color red', 'channel_marker --name channel_marker_green --color green',
    # Airfield
    'windsock', 'runway_light --light white', 'wheel_chocks', 'boarding_stairs', 'ground_power_unit', 'baggage_cart --load bags', 'fuel_tank --kind lying --label yes', 'fuel_tank --name fuel_tank_standing --kind standing --size 2.4,4,2.4', 'radar_dish', 'tool_trolley', 'engine_stand --engine radial',
    # Military
    'gabion_barrier', 'concrete_barrier --paint bare', 'concrete_barrier --name concrete_barrier_striped --paint stripes', 'barrier_gate', 'guard_booth', 'razor_wire --posts none', 'razor_wire --name razor_wire_stakes --posts stakes', 'tank_trap', 'ammo_crate --kind wood --label yes', 'ammo_crate --name ammo_crate_steel --kind steel', 'weapon_locker',
    'military_tent', 'camo_net', 'field_radio', 'searchlight', 'siren', 'radio_mast --name radio_mast_section --part section', 'radio_mast --name radio_mast_top --part top', 'satellite_dish',
    # Streets
    'utility_pole --kind wood', 'utility_pole --name utility_pole_concrete --kind concrete', 'transformer --kind box --label yes', 'transformer --name transformer_can --kind can', 'electrical_cabinet --label yes', 'generator --kind housing', 'generator --name generator_portable --kind portable --size 0.7,0.55,0.5', 'solar_panel --kind stand', 'solar_panel --name solar_panel_roof --kind roof',
    'road_sign --shape round', 'road_sign --name road_sign_triangle --shape triangle', 'traffic_cone', 'road_barricade', 'rubbish_bin --kind wheelie', 'rubbish_bin --name rubbish_bin_street --kind street', 'dumpster', 'rubbish_heap', 'bus_stop --kind shelter', 'park_bench --kind iron', 'park_bench --name park_bench_concrete --kind concrete',
    'billboard', 'phone_booth', 'mailbox --kind house', 'fire_hydrant', 'roadside_shrine',
    # Homes
    'hammock --posts posts', 'hammock --name hammock_hooks --posts trees', 'clothes_line --washing full', 'water_tank --color black', 'water_tank --name water_tank_blue --color blue', 'air_conditioner', 'tv_antenna', 'fridge --state standing', 'fridge --name fridge_dumped --state dumped --size 0.65,0.65,1.7', 'gas_cooker', 'sink_unit', 'washing_machine --state good', 'washing_machine --name washing_machine_junk --state junk',
    'television --kind tube', 'television --name television_flat --kind flat --size 1,0.65,0.3', 'radio', 'fan --kind standing', 'fan --name fan_ceiling --kind ceiling --size 1.2,0.4,1.2', 'fan --name fan_table --kind standing --size 0.32,0.45,0.28', 'sofa', 'sofa --name armchair --size 0.95,0.85,0.9', 'toilet --kind toilet', 'toilet --name washbasin --kind basin --size 0.55,0.95,0.45', 'toilet --name shower --kind shower --size 0.8,2.2,0.8',
    'barbecue', 'bicycle --pose stand', 'bicycle --name bicycle_lying --pose lying --size 1.1,0.6,1.75', 'tyre_stack', 'tyre_stack --name tyre --size 0.65,0.2,0.65', 'tyre_stack --name tyre_pot --use pot', 'food_cart', 'shop_shelf --goods full', 'shop_shelf --name shop_shelf_empty --goods empty', 'drinks_cooler --contents full', 'cash_register --kind register', 'cash_register --name safe --kind safe',
    # Older types in a modern version
    'modern_table', 'modern_chair', 'modern_stool', 'modern_stool --name modern_bar_stool --size 0.4,0.75,0.4', 'modern_bench', 'modern_bar_counter', 'modern_bed --frame steel --bedding made', 'modern_cupboard', 'modern_drawer_chest', 'modern_shelf', 'modern_kitchen_table', 'modern_bucket --kind plastic', 'modern_bottle --kind glass', 'modern_bottle --name modern_bottle_plastic --kind plastic', 'modern_lantern --kind petrol', 'modern_lantern --name modern_lantern_battery --kind battery',
    'modern_workbench', 'modern_tool_rack', 'modern_ladder --kind leaning', 'modern_ladder --name modern_ladder_step --kind step', 'modern_wheelbarrow', 'modern_rope_coil', 'modern_net_pile', 'modern_lobster_pot', 'modern_anchor', 'modern_fishing_rod', 'modern_market_stall', 'modern_awning', 'modern_tent', 'modern_backpack', 'modern_railing --style bars', 'modern_railing --name modern_railing_upright --style upright',
    'modern_mine_support --shape arch', 'modern_mine_support --name modern_mine_support_frame --shape frame', 'modern_mine_cart', 'modern_warning_sign --shape square', 'modern_warning_sign --name modern_warning_sign_triangle --shape triangle', 'modern_rubble')
foreach ($piece in $pieces) {
    dotnet $tool make @($piece -split ' ') --look $Look --wear 0.45 --shared --out $Out | Out-Null
    if ($LASTEXITCODE) { throw "$piece failed" }
}
