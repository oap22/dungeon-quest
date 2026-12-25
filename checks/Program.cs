using System;
using System.Numerics;
if(Environment.GetEnvironmentVariable("QUEST_PEERS") is string file){
    foreach(bool west in new[]{true,false}){
        var proof=new PeerProof(Visit.Resume(System.IO.File.ReadAllText(file)),(v,id)=>Console.WriteLine(id));
        proof.Play(west);
        Console.WriteLine("PASS "+string.Join(", ",proof.Game.Progress.Victories));
    }
    return;
}
if(Environment.GetEnvironmentVariable("QUEST_END") is string path){
    var proof=new ThirdProof(Visit.Resume(System.IO.File.ReadAllText(path)));
    proof.Play(new[]{"coast","expanse","reach"});
    Console.WriteLine("PASS three regions");
    var ending=new EndingProof(proof.Game,(v,id)=>Console.WriteLine(id));
    ending.Play();
    Console.WriteLine("PASS morning");
    ending.Postgame();
    Console.WriteLine("PASS memories and seven secrets");
    return;
}
if(Environment.GetEnvironmentVariable("QUEST_PATHS")!=null){PathChecks.Measure();return;}
if(float.TryParse(Environment.GetEnvironmentVariable("QUEST_HEAT"),out float heat))FoeMind.Heat=FoeMind.SharpHeat=heat/100;
if(float.TryParse(Environment.GetEnvironmentVariable("QUEST_LEAST"),out float least))FoeMind.Least=least/100;
if(Environment.GetEnvironmentVariable("QUEST_SHARP") is {Length:>0} sharp)FoeMind.AllSharp=sharp=="all";
// The nets of the practice room take the place of the fixed rules, so that every check asks its questions of them too.
if(Environment.GetEnvironmentVariable("QUEST_NETS") is {Length:>0} nets){
    foreach(string kind in FoeSchool.Rooms.Keys)if(BrainFile.Stored(kind,nets) is {} net)Wit.Brains[kind]=net.Levels[^1].Brain;
    foreach(string boss in Cunning.Choices.Keys)if(BrainFile.Stored(boss,nets) is {} net)Cunning.Nets[boss]=net.Levels[^1].Brain;
}
if(Environment.GetEnvironmentVariable("QUEST_FOES") is string foes){
    string work=Environment.GetEnvironmentVariable("QUEST_OUT") ?? throw new ArgumentException("QUEST_OUT names a folder for the runs");
    if(Environment.GetEnvironmentVariable("QUEST_PUBLISH") is {Length:>0} models)FoeSchool.Publish(foes,work,models);else FoeSchool.Train(foes,work);
    return;
}
if(Environment.GetEnvironmentVariable("QUEST_CLIMB") is {Length:>0} climb){YlvaraClimb.Run(climb);return;}
if(Environment.GetEnvironmentVariable("QUEST_STORY") is {Length:>0} story){StorySchool.Publish(story);return;}
if(Environment.GetEnvironmentVariable("QUEST_JOBS") is {Length:>0} jobs){FightJobs.Run(jobs);return;}
if(Environment.GetEnvironmentVariable("QUEST_CLIMB") is {Length:>0} threads){HollowClimb.Run(threads);return;}
if(Environment.GetEnvironmentVariable("QUEST_GATHER") is {Length:>0} pool){NetSchool.Pool(pool);return;}
if(Environment.GetEnvironmentVariable("QUEST_PUBLISH") is {Length:>0} runs){NetSchool.Publish(runs);return;}
if(Environment.GetEnvironmentVariable("QUEST_DESIGN") is {Length:>0} design){NetSchool.Train(design);return;}
if(Environment.GetEnvironmentVariable("QUEST_TRIAL") is {Length:>0} trials){foreach(string one in trials.Split(':'))Trials.Run(one);return;}
if(Environment.GetEnvironmentVariable("QUEST_ONLY")=="designs"){DesignChecks.Run();return;}
if(Environment.GetEnvironmentVariable("QUEST_TRAIN") is {Length:>0} weights){BossSchool.Train(weights);return;}
if(int.TryParse(Environment.GetEnvironmentVariable("QUEST_CLIMB"),out int climbers)){CaelanClimb.Run(climbers);return;}
if(Environment.GetEnvironmentVariable("QUEST_PROVE") is {Length:>0} proven){BossSuite.Get(proven).Prove();return;}
if(Environment.GetEnvironmentVariable("QUEST_ARENA") is {Length:>0} arena){BossSchool.Arena(BossSchool.Pick(),int.Parse(arena));return;}
if(Environment.GetEnvironmentVariable("QUEST_BOUTS") is {Length:>0} only){if(only=="Mudbell"){Visit.Trialled("burrow/6","sword");ToadChecks.Run();return;}BoutChecks.Run(only=="1"?"":only);return;}
if(Environment.GetEnvironmentVariable("QUEST_START") is {Length:>0} save){
    switch(Environment.GetEnvironmentVariable("QUEST_BOSS")){
        case "aldren":MillChecks.WriteStart(save);break;
        case "road":FocusChecks.WriteStart(save);break;
        case "varkun":BossFair.WriteStart(VarkunChecks.Caldera(),save);break;
        case "nerath":BossFair.WriteStart(NerathChecks.Deep(),save);break;
        case "azhar":BossFair.WriteStart(AzharChecks.Tomb(),save);break;
        case "ylvara":BossFair.WriteStart(YlvaraChecks.Lake(),save);break;
        case "caelan":BossFair.WriteStart(CaelanChecks.Oath(),save);break;
        case "auren":BossFair.WriteStart(AurenChecks.Dream(),save);break;
        default:HollowChecks.WriteStart(save);break;
    }
    return;
}
switch(Environment.GetEnvironmentVariable("QUEST_ONLY")){
    case "aldren":AldrenChecks.Run();return;
    case "aldren-wins":AldrenChecks.Wins();return;
    case "hollow":HollowChecks.Run();return;
    case "varkun":VarkunChecks.Run();return;
    case "nerath":NerathChecks.Run();return;
    case "azhar":AzharChecks.Run();return;
    case "ylvara":YlvaraChecks.Run();return;
    case "caelan":CaelanChecks.Run();return;
    case "auren":AurenChecks.Run();return;
    case "brains":BrainChecks.Run();return;
    case "suites":BossSuite.RunAll();return;
    case "paths":PathChecks.Run();return;
    case "focus":FocusChecks.Run();return;
    case "practice":PracticeChecks.Run();return;
    case "hero":HeroChecks.Run();return;
}
if(Environment.GetEnvironmentVariable("QUEST_BELOW")=="yes"){BelowChecks.Run();return;}
if(Environment.GetEnvironmentVariable("QUEST_PLACES")=="yes"){ExpanseChecks.Run();ReachChecks.Run();SupperChecks.Run();CastleChecks.Run();return;}
// QUEST_PART="2/3" runs every third group of checks, from the second on. All parts together are the whole run.
var (part,parts)=Environment.GetEnvironmentVariable("QUEST_PART")?.Split('/') is {Length:2} some?(int.Parse(some[0]),int.Parse(some[1])):(1,1);
if(parts<1 || part<1 || part>parts)throw new ArgumentException("QUEST_PART is a number of all parts, such as 2/3");
var groups=new Action[]{
    WeaponChecks.Run,SceneryChecks.Run,CampaignSaveChecks.Run,SecretChecks.Run,()=>BoutChecks.Run(),
    ToadChecks.Run,WealdChecks.Run,WitChecks.Run,HordeChecks.Run,MillChecks.Run,
    MillRoadChecks.Run,FocusChecks.Run,AldrenChecks.Run,ThirdChecks.Run,HallChecks.Run,BlessingChecks.Run,
    GiftChecks.Run,HollowChecks.Run,VarkunChecks.Run,NerathChecks.Run,AzharChecks.Run,
    YlvaraChecks.Run,CaelanChecks.Run,AurenChecks.Run,BossSuite.RunAll,BrainChecks.Run,DesignChecks.Run,
    PracticeChecks.Run,HeroChecks.Run,PathChecks.Run,VillageChecks.Run,BelowChecks.Run,CopyChecks.Run,PeaksChecks.Run,
    CoastChecks.Run,ExpanseChecks.Run,ReachChecks.Run,SupperChecks.Run,CastleChecks.Run,
    SoundChecks.Run,
};
for(int i=part-1;i<groups.Length;i+=parts)groups[i]();
void Check(bool ok) { if (!ok) throw new Exception("Movement check failed"); }
for (int i = 0; i < 8; i++)
{
    var s = new StreetRun();
    var d = new Vector2(MathF.Cos(i * MathF.PI / 4), MathF.Sin(i * MathF.PI / 4));
    var start = s.Feet;
    s.Step(d, false, 1f / 60);
    Check(s.Feet == start && s.Facing == i);
    for (int j = 0; j < 15; j++) s.Step(d, false, 1f / 60);
    float expected = i % 2 == 0 ? 22.75f : 19.3375f;
    Check(Math.Abs(s.Travel - expected) < .01);
    Check(Vector2.Distance(s.Feet, start + d * expected) < .01);
    s.Step(Vector2.Zero, false, 1f / 60);
    Check(!s.Moving && s.Facing == i);
}
var filter = new StickFilter();
Check(filter.Read(new(.24f, 0)) == Vector2.Zero);
for (int frame = 0; frame < 120; frame++)
    Check(filter.Read(new(.85f, frame % 2 == 0 ? .08f : -.08f)) == Vector2.UnitX);
Check(filter.Read(new(.22f, 0)) == Vector2.UnitX);
Check(filter.Read(-Vector2.UnitX) == -Vector2.UnitX);
Check(filter.Read(new(.17f, 0)) == Vector2.Zero);
Check(Vector2.Distance(filter.Read(Vector2.One), Vector2.Normalize(Vector2.One)) < .001f);
var game = new StreetRun();
void Walk(int x, int y, int ticks) { for (int j = 0; j < ticks; j++) game.Step(new(x, y), false, 1f / 60); }
void Use() => game.Step(Vector2.Zero, true, 1f / 60);
Walk(1, 0, 520); Use(); Check(!game.Open && game.Feet.X < 473 && !game.Moving);
Walk(-1, 0, 238); Use(); Use(); Check(game.HasKey);
Walk(1, 0, 480); Use(); Check(game.Open && !game.HasKey);
Walk(1, 0, 120); Check(game.Won);
Console.WriteLine("8 taps, 8 holds, directional travel, release, wall, chest, gate and flag passed");

var turn = new StreetRun();
void Tick(Vector2 dir) => turn.Step(dir, false, 1f / 60);
for (int j = 0; j < 5; j++) Tick(Vector2.UnitX);
var before = turn.Feet;
Tick(-Vector2.UnitY);
Check(turn.Feet.X > before.X && turn.Feet.Y < before.Y && turn.Facing == 7);
for (int j = 0; j < 3; j++) Tick(-Vector2.UnitY);
Check(turn.Facing == 6);
float x = turn.Feet.X;
for (int j = 0; j < 8; j++) Tick(Vector2.UnitY);
Check(Math.Abs(turn.Feet.X - x) < .001 && turn.Facing == 2);
Tick(Vector2.Zero);
before = turn.Feet;
for (int j = 0; j < 10; j++) Tick(new Vector2(.1f, .1f));
Check(turn.Feet == before);
Console.WriteLine("Cardinals travel 22.75 and diagonals 19.3375 screen pixels in 13 moving ticks. Turn, reversal, neutral passed.");
foreach (float rate in new[] { .7f, 1f, 1.8f })
{
    game = new StreetRun { Rate = rate };
    Walk(1, 0, 600);
    Check(game.Feet.X < 473 && !game.Moving);
    for (int i = 0; i < 600 && game.Feet.X > 60; i++) Walk(-1, 0, 1);
    Use();
    Check(game.HasKey);
    Walk(1, 0, 600);
    Use();
    Check(game.Open);
    Walk(1, 0, 160);
    Check(game.Won);
}
Console.WriteLine("Key and flag route passed at minimum, default and maximum speeds.");

foreach (float rate in new[] { .7f, 1f, 1.8f })
{
    foreach (var (direction, speed) in new[]{
        (Vector2.UnitX,105f),(Vector2.One,89.25f),
        (new Vector2(.9238795f,.3826834f),97.125f)})
    {
        var s = new StreetRun { Rate = rate };
        var origin = s.Feet;
        for (int j = 0; j < 13; j++) s.Step(direction, false, 1f / 60);
        Check(Math.Abs(Vector2.Distance(s.Feet, origin) - speed * rate / 6) < .001);
    }
}
Console.WriteLine("Axis, two-button diagonal and intermediate stick pace verified at three rates.");

foreach (int seed in new[] { 47, 83, 7 })
{
    var village = new Town(seed);
    var player = new StreetRun(village);
    var replay = new StreetRun(new Town(seed));
    Check(village.People.Length == 17 && village.Clear(player.Feet));
    for (int i = 0; i < 7200; i++)
    {
        var d = i % 900 < 300 ? Vector2.UnitX : i % 900 < 540 ? -Vector2.UnitY : Vector2.Zero;
        player.Step(d, false, 1f / 60);
        replay.Step(d, false, 1f / 60);
        Check(village.Clear(player.Feet));
        for (int id = 0; id < village.People.Length; id++)
        {
            var p = village.People[id];
            Check(village.Clear(p.Feet, p));
            Check(p.Feet == replay.Village.People[id].Feet);
            if (p.Radius == 0) Check(p.Feet == p.Home);
        }
    }
    foreach (var p in village.People)
    {
        if (p.Radius > 0) Check(p.Distance > 25);
        // A point directly south can now belong to another resident's conversation range.
        var beside = p.Feet;
        for (int j = 0; j < 16; j++)
        {
            var angle = j * MathF.PI / 8;
            var candidate = p.Feet + 16 * new Vector2(MathF.Sin(angle), MathF.Cos(angle));
            if (village.Clear(candidate) && Array.TrueForAll(village.People,
                other => other == p || Vector2.Distance(other.Feet, candidate) > 16.01f))
            {
                beside = candidate;
                break;
            }
        }
        Check(village.Clear(beside));
        var start = p.Feet;
        village.Step(beside, true, 1f / 60);
        Check(village.Prompt(beside).Contains(p.Name));
        for (int j = 0; j < 60; j++) village.Step(beside, false, 1f / 60);
        Check(start == p.Feet);
    }
}
Console.WriteLine("Three 120-second town traces passed: resident bounds, separation, replay, wandering, posts and conversations.");

var pending = new System.Collections.Generic.Queue<Vector2>();
var reached = new System.Collections.Generic.HashSet<Vector2>();
pending.Enqueue(new(320, 530));
while (pending.TryDequeue(out var point))
{
    if (!Town.Street(point) || !reached.Add(point)) continue;
    pending.Enqueue(point + Vector2.UnitX * 5);
    pending.Enqueue(point - Vector2.UnitX * 5);
    pending.Enqueue(point + Vector2.UnitY * 5);
    pending.Enqueue(point - Vector2.UnitY * 5);
}
foreach (int y in new[] { 205, 505, 805 })
    foreach (int doorX in new[] { 160, 320, 480, 800, 960 })
        Check(reached.Contains(new(doorX, y)));
Console.WriteLine("All 15 frontages reachable from spawn through static terrain.");

GearChecks.Run();
SaveChecks.Run();
CombatChecks.Run();
ReflectionChecks.Run();
