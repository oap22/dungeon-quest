# Lantern Rain • city approach

[City run in Godot](city.mp4) · [Bridge](city-112.png) · [Market](city-370.png) · [Tavern](city-667.png)

Open sample/project.godot in Godot 4.5.1 and press F5 for the repeating scripted pass. The camera follows the jog from the far quay to the tavern stairs at 960 × 540. The replay jumps back to the quay. This is an art study without player input or gameplay collision.

The sample/city folder freezes copies of the buildings modules, arrival layout and furnishings, and the four directions used from the traveller jog pixel atlas. compose_city.py builds the canal and bridge, combines the paving with worn stone, and bakes the building and street lighting. Godot draws the depth-sorted props, moving traveller with local lights, boot shadows, wet glints, rings and rain. The provisional layout footprints are approximate. Keep the original art projects as the source of edits.

To reproduce from this folder with Godot on PATH, use the bundled route or rebuild with `node city_motion.cjs /path/to/docs/art/traveller`.

    uv run --with numpy --with pillow python compose_city.py
    godot --path sample --headless --import
    godot --path sample -- --capture
    uv run --with numpy --with pillow --with imageio-ffmpeg python export_city.py

## Earlier approaches

[Northbound jog](jog.mp4) · [Walk study](arrival.mp4) · [Still](jog.png)

Both earlier arrival scenes use 960 × 540 from the project settings. This gives 10% smaller apparent scale at the same screen size than 864 × 486, preserving the source pixels. city_frame.py extends the square with temporary market fronts. Run it after square.py. The separate earlier comparison scenes below retain their historical camera sizes.

## Shared scale for Dungeon Quest

World views use the same framing for streets, buildings, people, enemies and encounters. Use nearest sampling and integer display scaling. Keep the same world units when switching between a following camera and a fixed room. The player's northbound run occupies 86–95 pixels of height. Fit each source to that common ground scale once, with feet on the walkable surface. Keep UI legibility independent of world scale.

Every boss must read as bigger than the player at the same depth, including optional bosses and each combat phase. Check the actual body without shadows, auras, weapons or effects. Ordinary foes may vary. Use a side-by-side visual review as well as the area screen below, especially for low or elongated bodies. No extra boss-only camera zoom is needed.

    uv run --with pillow python scale_check.py

Pass transparent single-pose boss PNGs after the script name, at actual world pixel size. The checker flags a body covering no more solid pixels than the largest player jog frame. No boss assets have been verified here.

## Original isolated weather study

[Preview](opening.gif) · [Compare stonework](stones.gif)

The original opening.tscn needs no script or plugin. Use check.gd for its native capture. The sample uses a provisional 192 × 144 viewport at integer zoom. It includes the selected restrained rain and the proposed worn stonework. All artwork was drawn procedurally for this study using study.py and paving.py.

For integration, copy opening.tscn and the five sample PNGs into a project root, then move them together in the Godot editor to update resource paths. Keep nearest filtering, lossless compression and mipmaps off. Use the Compatibility renderer for the intended additive blend. Ground, additive reflection, rings, lamp and foreground rain draw in that order. The lamp base is near (149,87). Terrain and lighting are a matched patch, not repeating world tiles. The rain currently follows the patch. Separate it into a screen layer before testing a moving camera.

The three sheets run in sync, eight columns by six rows, left to right, 60 ms per frame. The 2.88 s loop has no duplicate final frame. To reproduce checks from this directory with Godot on PATH run

    godot --headless --path sample --import
    godot --headless --path sample --script res://check.gd
    uv run --with numpy --with pillow verify.py

The last check decodes the Godot 4.5.1 lossless WebP texture payloads, compares visible pixels and alpha, and generates the GIF with CPU compositing. It cannot verify GPU output. For a renderer check run

    godot --path sample --script res://check.gd -- --capture

This writes 49 frames in sample/.godot including frame zero after the wrap. Compare frame 4 with the right side of stones.png at nearest 2×. Check the lamp base, warm glints and the blue streaks crossing the lantern.

To rebuild originals run study.py then paving.py with NumPy and Pillow. Copy worn.png, worn-light.png, lantern.png, rings.png and rain.png into sample before reimporting. The duplicate files keep the sample independently portable.

### Godot 4.5.1 capture

After capture, run verify.py again to compare the GPU output against the original PNG layers. [Synchronized comparison](engine.gif) shows the source on the left and the Apple M4 Pro Compatibility capture on the right. See [lossless frame 4](engine.png) and [native GPU frame](godot-native.png). The 48-frame test recorded 99.5023% exact RGB pixels, maximum channel difference 1/255, and identical frames 0 and 48. The test advances the player manually, so it checks frame content and sequence but does not benchmark real-time presentation.

### Following the traveller

[Godot video](crossing.mp4) · [Native preview](crossing.gif) · [Lossless still](crossing.png)

Open sample/project.godot, select crossing.tscn and run the current scene (F6). F5 runs the current city approach. The crossing uses a 384 × 216 trial viewport, integer camera tracking, a taller fixture, a larger rain sheet in screen space, and a warm directional highlight on the traveller. Puddle rings stay fixed to the ground. The pass deliberately restarts after eight strides.

Walk.png is a local copy from the traveller thread's docs/art/traveller/sprites/Walk.png. This is the earlier timing study, not the detailed idle design. East uses row 2, 24 cells per 0.88 seconds, pivot (80,99), and 32 px travel per cycle. The test plays the cycle backwards because the original contact foot moves forwards. This reverses the cloth too. The nominal foot still travels about 3.3 px in stance. The production walk needs independent cloth timing and planted feet.

Run the following from this folder to reproduce. Godot 4.5.1 Compatibility was used on an M4 Pro. The harness advances at fixed timestamps for recording, so video FPS is not a performance measurement.

    uv run --with numpy --with pillow python street.py
    godot --path sample --headless --import
    godot --path sample res://crossing.tscn -- --capture
    uv run --with imageio-ffmpeg --with pillow --with numpy python export_walk.py

The 423-frame capture checks the camera offset against a road strip near the top of every frame, allowing for rain. At least 97.9% of the strip matched exactly in every frame.

### Camera comparison

[Video](camera-distance.mp4) · [Godot frame 175](camera-distance.png)

Open sample/compare.tscn and press F6 for both views. The left viewport is 384 × 216 at 3× and the right is 576 × 324 at 2×. Both put the feet about 80% down the frame. The wide camera adds a tree line and continues the screen-space rain at the edges. The project default is unchanged.

    uv run --with pillow python verge.py
    godot --path sample --headless --import
    godot --path sample res://compare.tscn -- --capture
    uv run --with imageio-ffmpeg --with pillow python export_compare.py

The capture checks both native viewports at each timestamp. The wide view contains the original view at (96,86). All 423 shared regions also matched the earlier crossing capture exactly before encoding. These are trial distances with the provisional walk sheet.

### Second distance study

[New walk](detailed-distance.mp4) · [Original walk control](village-distance.mp4) · [East sprites at similar heights](sprite-check.png)

Run sample/detailed.tscn with F6 for 576 × 324 versus 864 × 486. The previous placeholder remains available in sample/village.tscn. Both show the same east-facing street with provisional cottages at its northern edge. The second framing preserves the feet near 80% of the viewport height. The extended camera repeats screen rain outside the original patch.

The east sheet is a local copy of the traveller thread's walk/godot/play/e.png. sprite_check.py prepares a half-size sheet with 80 × 108 cells, pivot (40,95), 24 poses at 25 fps and a 48-pixel stride. This walk runs forward. The 308-frame export uses a fixed 60 Hz capture clock. The earlier walk uses different timing so compare within each video.

    uv run --with pillow python sprite_check.py
    uv run --with pillow python verge.py
    godot --path sample --headless --import
    godot --path sample res://detailed.tscn -- --capture
    uv run --with imageio-ffmpeg --with pillow python export_compare.py --detailed

For the control, substitute village.tscn and --village and retain the earlier wide capture for the exact pixel check.

### Northbound tavern arrival • original 864 × 486 comparison, now 960 × 540

[Walk](arrival.mp4) · [Light run](jog.mp4) · [Ankle comparison at one-third speed](ankles.gif)

Run sample/arrival.tscn or sample/jog.tscn with F6. The camera follows the traveller until the foot of the steps, then restarts. This is a fixed art pass. It has no input, collision or interior transition. Rain is in screen space, puddles and firelight in world space. square.py draws the original tavern and well, foliage, street, terrace and reflection atlas. The layout is a visual study.

The north and east walk sheets use a weather-local adaptation of the traveller thread's walk/rig.cjs. The boot shaft follows the knee-to-ankle angle, the sole follows the foot, and a leather overlap covers the pivot. The swing has less vertical lift. feet.gd places shadows at the projected feet. The light run uses the traveller team's separate jog/godot/pixel/n.png and its own contact data. No other direction or shared rig has been changed.

All runtime art ships in sample. For offline rebuilds, pass the path of the traveller source directory containing idle/bake.cjs, idle/png.cjs and turnaround.png as TRAVELLER_ART. The temporary atlas and joint data go in sample/.godot. The gait and camera checks run independently.

    node gait/bake.cjs "$TRAVELLER_ART"
    uv run --with pillow python boots.py
    uv run --with pillow python ankle_preview.py
    uv run --with numpy --with pillow python square.py
    uv run --with numpy --with pillow python city_frame.py
    godot --path sample --headless --import
    godot --path sample res://arrival.tscn -- --capture
    uv run --with numpy --with pillow --with imageio-ffmpeg python export_arrival.py arrival

For the alternate pass substitute jog.tscn and jog. The 60 Hz capture is deterministic, not a real-time performance benchmark. boots.py checks both ankles and lower boots against the torso's connected silhouette on all 48 walk poses and checks planted ground points before pixel rounding.
