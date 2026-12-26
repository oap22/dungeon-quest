using Godot;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using V=System.Numerics.Vector2;

// Frame times of every place in the game, with a fingerprint of every frame.
// QUEST_BENCH="FRAMES [place ...]", and QUEST_LOOK_SAVE names the save. No place means all of them. tools/bench.sh runs it.
// draw_mid is the middle draw time. It stays steady when the machine is busy.
// Two builds that print the same fingerprint drew the same pixels, so a change for speed can prove that it changed nothing else.
public partial class Room
{
    void Bench(string request)
    {
        var words=request.Split(' ',StringSplitOptions.RemoveEmptyEntries);
        int count=int.Parse(words[0]);
        string save=File.ReadAllText(OS.GetEnvironment("QUEST_LOOK_SAVE"));
        var places=words.Length>1?words[1..]:Visit.Everywhere().ToArray();
        titleActive=false;
        GD.Print("BENCH place first_ms step_ms draw_ms draw_p99 send_ms kb_per_frame draw_mid fingerprint");
        foreach(string place in places){
            try{Time(place);}catch(Exception ex){GD.Print($"BENCH {place} stopped: {ex.GetType().Name} {ex.StackTrace.Split('\n')[0].Trim().Split(" in ")[0]}");}
        }
        GetTree().Quit();
        void Time(string place)
        {
            string page=place.Split(':')[0];
            paused=place!=page && Enum.TryParse<Page>(page,out var menu);
            if(paused){Enum.TryParse(page,out menu);openness=1;this.page=Page.Saves;SelectPage(menu);}
            visit=Visit.Peek(save,(paused?place.Split(':')[1]:place).TrimEnd('!'),null,place.EndsWith('!'));
            mill=null;clock=7;guardRaised=attack=talk=false;
            var watch=Stopwatch.StartNew();
            Render();
            double first=watch.Elapsed.TotalMilliseconds,step=0,send=0;
            var draws=new List<double>();
            ulong print=frame.Fingerprint(14695981039346656037);
            // Two passes over the same time: warm up, then measure. Both go into the fingerprint.
            long used=0;
            for(int i=0;i<count*2;i++){
                bool timed=i>=count;
                long bytes=GC.GetAllocatedBytesForCurrentThread();
                visit.Hero.ChangeHealth(visit.Hero.MaxHearts);
                float turn=i/40*2.4f;
                watch.Restart();
                if(paused)clock+=1f/60;
                else{
                    if(i%25==9)attack=true;
                    StepPlayer(1f/60,i%80<60?new V(MathF.Cos(turn),MathF.Sin(turn)):V.Zero,V.Zero);
                    clock+=1f/60;
                }
                double a=watch.Elapsed.TotalMilliseconds;
                Render();
                double b=watch.Elapsed.TotalMilliseconds;
                screen.Update(frame.Image);
                double c=watch.Elapsed.TotalMilliseconds;
                if(timed){step+=a;draws.Add(b-a);send+=c-b;used+=GC.GetAllocatedBytesForCurrentThread()-bytes;}
                print=frame.Fingerprint(print);
            }
            draws.Sort();
            GD.Print($"BENCH {place} {first:F2} {step/count:F4} {draws.Average():F3} {draws[draws.Count*99/100]:F3} {send/count:F3} {used/1024.0/count:F1} {draws[draws.Count/2]:F3} {print:x16}");
        }
    }
}

public sealed partial class Canvas
{
    internal ulong Fingerprint(ulong hash)
    {
        foreach(uint p in pixels)hash=(hash^p)*1099511628211;
        return hash;
    }
}

public sealed partial class Visit
{
    /// <summary>Every place that Peek can open. A ! starts the fight there.</summary>
    internal static IEnumerable<string> Everywhere()
    {
        foreach(string place in "Bridge Green Inn Store Bakery Apothecary Riverside Riverside! Road Lowering Night Letter Drawing Credits FirstDream SecondDream Six Seven".Split(' '))yield return place;
        for(int room=0;room<7;room++)yield return "Mill:"+room;
        yield return "Mill:4!";
        foreach(string page in "Gear Relics Map Journal System Saves".Split(' '))yield return page+":Green";
        foreach(string area in country.Keys)yield return area;
        foreach(string area in country.Keys)yield return area+"!";
    }
}
