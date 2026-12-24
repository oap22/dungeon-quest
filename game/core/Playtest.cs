using Godot;
using System;
using System.IO;
using System.Linq;

// Playtest one fight again and again. The foe keeps what it learned between fights, as it does in the story.
// QUEST_PLAYTEST names a folder with start.json. Nothing outside that folder is read or written.
// Use Playtest.command to start it.
public partial class Room
{
    string playtest,start,ring;
    string MemoryFile=>Path.Combine(playtest,"memory.json");
    int bout,blows;
    float seconds,lost,rematch;
    bool counted;
    void OpenPlaytest(string folder)
    {
        playtest=saveRoot=folder;
        ReadSettings();
        start=File.ReadAllText(Path.Combine(folder,"start.json"));
        Visit.Journey memory=null;
        try{if(File.Exists(MemoryFile))memory=Visit.Resume(File.ReadAllText(MemoryFile)).Progress;}
        catch(Exception ex) when(ex is IOException or InvalidDataException or System.Text.Json.JsonException){
            Log("The old memory does not fit this version. The foe starts fresh.");
        }
        NextBout(memory);
        Log($"\n{DateTime.Now:MMM d HH:mm}. The foe has taken {Lessons()} lessons before this session.");
    }
    /// <summary>The start again, with what the foe knows.</summary>
    Visit Afresh(Visit.Journey memory)
    {
        var next=Visit.Resume(start);
        if(memory!=null)(next.Progress.Grudges,next.Progress.Recalled,next.Progress.Habits,next.Progress.Deaths)=(memory.Grudges,memory.Recalled,memory.Habits,memory.Deaths);
        return next;
    }
    void NextBout(Visit.Journey memory)
    {
        visit=Afresh(memory);
        ring=visit.Progress.Area;
        // As many guardians have fallen as at this point of the story. A save with these victories would need whole dungeons, so it is never written.
        if(visit.Chamber?.Guardian is {Length:>0} guardian){
            int place=Array.IndexOf(Visit.StoryOrder,guardian);
            bool late=OS.GetEnvironment("QUEST_LATE")=="1";
            int fallen=place<3?late?2:1:place<6?late?5:3:6;
            visit.Progress.Victories=Visit.StoryOrder.Where(name=>name!=guardian).Take(fallen).ToArray();
            visit.Hero.MaxHearts=visit.EarnedHearts;
        }
        // Aldren waits in the mill. The other guardians stand in halls.
        if(visit.Shrine==null)visit.EnterHall();
        if(OS.GetEnvironment("QUEST_PART") is "2" or "3"){
            int part=int.Parse(OS.GetEnvironment("QUEST_PART"));
            visit.Shrine?.Skip(part);
            (visit.Challenge as IBossFight)?.Skip(part);
        }
        visit.Hero.ChangeHealth(visit.Hero.MaxHearts);
        mill=null;lastArea=-1;
        bout++;
        blows=0;seconds=lost=rematch=0;counted=false;
    }
    int Lessons()=>visit.Progress.Grudges.Values.Sum(g=>g.Lessons.Values.Sum());
    void WatchBout(float dt,float before)
    {
        if(playtest==null)return;
        if(!counted){
            if(!visit.Locked)seconds+=dt;
            bool won=visit.Shrine!=null?visit.AldrenFallen:visit.Progress.Clears.Contains(ring),fell=!won && visit.Revival>0;
            float after=fell?0:visit.Hero.Hearts;
            if(after<before-.01f){blows++;lost+=before-after;}
            if(!won && !fell)return;
            counted=true;
            File.WriteAllText(MemoryFile,Afresh(visit.Progress).Save());
            Log($"Fight {bout}: you {(won?"won":"fell")} after {seconds:F0} s. {blows} hits on you, {blows/Math.Max(1,seconds)*60:F1} per minute, {lost:F1} hearts lost. {Lessons()} lessons. {Known()}");
        }
        rematch+=dt;
        // Let the fall or the victory play out first.
        if(rematch<6 || visit.Locked)return;
        NextBout(visit.Progress);
    }
    /// <summary>The clear habits in the shared profile, in words.</summary>
    string Known()
    {
        var h=visit.Progress.Habits;
        string Say(int one,string low,string high)=>h[one]<-.35f?low:h[one]>.35f?high:null;
        var words=new[]{Say(Habit.DodgeSide,"dodge west","dodge east"),Say(Habit.StepSide,"step west out of the ring","step east out of the ring"),
            Say(Habit.Guards,"rarely guard shots","guard shots"),Say(Habit.Quick,"reach the quiet ground late","reach the quiet ground early"),
            Say(Habit.Home,"stay in the west","stay in the east"),Say(Habit.Cuts,"leave the rootlings","cut the rootlings"),
            Say(Habit.Distance,"fight close","keep away"),Say(Habit.Heals,"drink late","drink early")}.Where(w=>w!=null).ToArray();
        return words.Length==0?"It sees no clear habit yet.":"It thinks you "+string.Join(", ",words)+".";
    }
    void Log(string line)
    {
        GD.Print(line);
        File.AppendAllText(Path.Combine(playtest,"fights.txt"),line+"\n");
    }
}
