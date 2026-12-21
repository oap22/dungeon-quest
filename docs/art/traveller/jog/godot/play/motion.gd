# Presentation study. Feed a movement intent at 32 Hz, even during idle.
extends RefCounted

const RUN = preload("jog.tres")
const LEVELS := 5
const CELL := Vector2(160,216)
const TICKS := 24
var phase := 0.0
var level := 0
var facing := ""
var sheet: SpriteFrames

func weight() -> float:
    return smoothstep(0.0, 1.0, float(level) / LEVELS)

func advance(moving: bool):
    level = clampi(level + (1 if moving else -1), 0, LEVELS)
    # Idle cloth cycles every 4 s. The jog takes 24/32 s. Never reset on a turn.
    phase = fposmod(phase + lerpf(0.1875, 1.0, weight()), TICKS)

func prepare(direction: String):
    # Keep just the current facing's intermediate poses in the review harness.
    if facing == direction:
        return
    var path: String = get_script().resource_path.get_base_dir().path_join("blend_"+direction+".png")
    var atlas: Texture2D = load(path)
    sheet = SpriteFrames.new()
    sheet.add_animation("poses")
    for i in 144:
        var cell := AtlasTexture.new()
        cell.atlas = atlas
        cell.region = Rect2(Vector2(i%12,floori(i/12.0))*CELL,CELL)
        cell.filter_clip = true
        sheet.add_frame("poses",cell)
    facing = direction

func display(hero: AnimatedSprite2D, direction: String):
    hero.pause()
    var index := roundi(phase) % TICKS
    if level == LEVELS:
        hero.sprite_frames = RUN
        hero.animation = "jog_"+direction
        hero.frame = index
    else:
        prepare(direction)
        hero.sprite_frames = sheet
        hero.animation = "poses"
        hero.frame = roundi(phase*2.0)%48 if level == 0 else 48+(level-1)*TICKS+index

# Signed displacement between two samples of the same planted boot, in play pixels.
# The drawing's ground-plane projection is shared with skeleton() in rig.cjs.
func contact(index: int, amount: float, angle: float) -> Vector2:
    var side := 1 if index < 12 else -1
    var along := (4-index%12)*6.0*amount + (1.0-amount)*side*cos(angle)*6.0
    var across := side*(13.0-3.5*amount)
    return Vector2(cos(angle)*along+sin(angle)*across,
        0.375*(sin(angle)*along-cos(angle)*across))

func step(moving: bool, angle: float) -> Vector2:
    var before := roundi(phase)%24
    var previous := weight()
    advance(moving)
    var after := roundi(phase)%24
    if previous == 0.0: before = after
    if level == 0: after = before
    if before%12 <= 8 and after%12 <= 8 and (before < 12) == (after < 12):
        return contact(before,previous,angle)-contact(after,weight(),angle)
    # Both feet clear the ground during flight.
    return Vector2(cos(angle),sin(angle)*0.375)*6.0*weight()
