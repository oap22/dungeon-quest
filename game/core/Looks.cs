using Godot;
using System;
using System.IO;
using System.Linq;
using V=System.Numerics.Vector2;

// Fast art review. Draws named places without playing through the story.
// QUEST_LOOK="outdir place[@x,y][+seconds][^gift][~Speaker[?]|~talkN][=label] ..."
// Places: Bridge Green Inn Store Apothecary Bakery Riverside Mill:3, a district
// such as deepwood, a hall such as mines/3, a menu page such as Gear or Journal, Title, a dream
// (FirstDream SecondDream Six Seven), Lowering, Night, Rest, Letter, Drawing or Credits. Add ! to start the hall's fight, or to bring back the bands of the mill road.
// ~guard holds the guard button for the whole time, so a foe near by gets the lock-on mark.
// A gift is coin, heart or an item id, shown as the player receives it.
// armsfight HALL draws what each weapon does in a real fight, such as armsfight grove/1.
// blades draws where the last four weapons touch the story.
// "hudfilm PLACE" draws the HUD in motion: the boss appears, takes a hit, then the player is hurt and heals.
// "bout HALL Move:part ..." lets a practice player fight there and draws the first moment of each move, such as Roll:0.5.
// "bout HALL film:from:to:rate" draws every frame of that time.
// "toad Move:part ..." does the same for Mudbell in the mill.
// "omens FOE PART FROM TO RATE" films any fight of the practice room. See OmenLook.
// QUEST_LOOK_SAVE names the save that supplies story progress.
public partial class Room
{
    partial void HollowLook(string folder,string[] words);
    partial void AurenLook(string folder,string[] words);
    partial void NerathLook(string folder,string[] words);
    partial void CaelanLook(string folder,string[] words);
    partial void VarkunLook(string folder,string[] words);
    partial void AzharLook(string folder,string[] words);
    partial void YlvaraLook(string folder,string[] words);
    partial void BladesLook(string folder,string save);
    partial void BriarLook(string folder,string save);
    partial void LookBelow(string directory,bool film);
    void Look(string request)
    {
        var words=request.Split(' ',StringSplitOptions.RemoveEmptyEntries);
        string save=File.ReadAllText(OS.GetEnvironment("QUEST_LOOK_SAVE"));
        if(words[1]=="roster"){visit=Visit.Resume(save);Roster(words[0]);GetTree().Quit();return;}
        if(words[1]=="auren"){AurenLook(words[0],words[2..]);GetTree().Quit();return;}
        if(words[1]=="nerath"){NerathLook(words[0],words[2..]);GetTree().Quit();return;}
        if(words[1]=="ylvara"){YlvaraLook(words[0],words[2..]);GetTree().Quit();return;}
        if(words[1]=="caelan"){CaelanLook(words[0],words[2..]);GetTree().Quit();return;}
        if(words[1]=="varkun"){VarkunLook(words[0],words[2..]);GetTree().Quit();return;}
        if(words[1]=="azhar"){AzharLook(words[0],words[2..]);GetTree().Quit();return;}
        if(words[1]=="hollow"){HollowLook(words[0],words[2..]);GetTree().Quit();return;}
        if(words[1] is "aldren" or "aldrenfilm"){AldrenLook(words[0],save,words[2..]);GetTree().Quit();return;}
        if(words[1]=="omens"){OmenLook(words[0],words[2..]);GetTree().Quit();return;}
        if(words[1]=="briar"){BriarLook(words[0],save);GetTree().Quit();return;}
        if(words[1] is "below" or "belowfilm"){LookBelow(words[0],words[1]=="belowfilm");GetTree().Quit();return;}
        if(words[1]=="wardrobe"){Wardrobe(words[0]);GetTree().Quit();return;}
        if(words[1] is "arms" or "armsfilm"){ArmsLook(words[0],words[1]=="armsfilm",words[2..]);GetTree().Quit();return;}
        if(words[1]=="bout"){BoutLook(words[0],save,words[2],words[3..]);GetTree().Quit();return;}
        if(words[1]=="toad"){ToadLook(words[0],save,words[2..]);GetTree().Quit();return;}
        if(words[1]=="blades"){BladesLook(words[0],save);GetTree().Quit();return;}
        if(words[1]=="armsfight"){ArmsFight(words[0],save,words[2]);GetTree().Quit();return;}
        if(words[1]=="hudfilm"){HudFilm(words[0],save,words[2]);GetTree().Quit();return;}
        var sheet=new Canvas(View.Width*2,View.Height*((words.Length)/2));
        for(int i=1;i<words.Length;i++){
            string word=words[i],label=null;
            float seconds=0;
            V? at=null;
            string who=null,gift=null;
            var posed=Gift.None;
            if(word.Split('=') is {Length:2} named){word=named[0];label=named[1];}
            if(word.Split('~') is {Length:2} said){word=said[0];who=said[1];}
            if(word.Split('^') is {Length:2} given){word=given[0];gift=given[1];}
            if(word.Split('+') is {Length:2} timed){word=timed[0];seconds=float.Parse(timed[1]);}
            if(word.Split('@') is {Length:2} placed){
                word=placed[0];
                var p=placed[1].Split(',');
                at=new(float.Parse(p[0]),float.Parse(p[1]));
            }
            if(word.StartsWith("Title")){
                // Title:N stands for a save with N victories, Title:Slots for the load list.
                OpenTitle();
                if(word.EndsWith("Slots")){
                    rows.Clear();choosingSlot=true;
                    for(int j=0;j<chapterSlots.Length;j++){dates[j]="Dec 21  14:58";rows.Add(new(chapterSlots[j],Choice.Slot,j));}
                    rows.Add(new("Back",Choice.Back));
                }else if(word.Split(':') is {Length:2} count)titleVictories=int.Parse(count[1]);
                titleTime=7+seconds;
                Picture(PaintTitle);
                continue;
            }
            // Map:deepwood opens a page while standing in that place. Gear@3,0 sets the cursor, and
            // System@5,1 opens the sixth row of that page. A second number of 2 waits for a button.
            string[] opened=word.Split(':');
            paused=Enum.TryParse<Page>(opened[0],out var menu);
            if(paused){BackExtra();systemRow=(int)(at?.X??0)%systemRows.Length;relic=(int)(at?.X??0)%RelicPlaces;openness=1;boardY=0;page=Page.Saves;SelectPage(menu);
                if(menu==Page.Gear){cursor=(int)(at?.X??0);placing=at?.Y==1;}
                else if(at?.Y>0){EnterSystem();if(at?.Y==2)waiting=WaitSeconds;}
                at=null;word=opened.Length>1?opened[1]:"Green";}
            visit=Visit.Peek(save,word.TrimEnd('!'),at,word.EndsWith('!'));
            // ~talk presses the action button once, ~talk3 three times.
            if(who!=null && who.StartsWith("talk")){
                int presses=who=="talk"?1:int.Parse(who[4..]);
                for(int j=0;j<presses;j++)visit.Step(1f/60,V.Zero,true);
            }else if(who!=null && who!="guard")visit.Voice(who);
            guardPress=guardRaised=who=="guard";
            mill=null;titleActive=false;clock=7;
            // A find is written door:Its_name, such as grove:Ember_Lantern.
            // A blessing is written with its guardian, such as Life:Sylvaran.
            if(gift?.StartsWith("Life:")==true)visit.ShowBlessing(gift[5..]);
            // A blessing at work in a fight is written Gift:Hush.
            else if(gift?.StartsWith("Gift:")==true)posed=Enum.Parse<Gift>(gift[5..]);
            else if(gift!=null && !(gift.Split(':') is {Length:2} find && visit.Announce(find[0],find[1].Replace('_',' '))))visit.Gain(gift);
            for(float t=0;t<seconds;t+=1f/60){
                visit.Hero.ChangeHealth(visit.Hero.MaxHearts);
                StepPlayer(1f/60,V.Zero,V.Zero);
                clock+=1f/60;
            }
            if(posed!=Gift.None && visit.Hero.Fight is {} fight){fight.Step(visit.Hero,visit.Gear,0);visit.Hero.Gifts.Pose(posed,fight);}
            Picture(Render);

            void Picture(Action paint){
                var watch=System.Diagnostics.Stopwatch.StartNew();
                paint();
                double first=watch.Elapsed.TotalMilliseconds;
                watch.Restart();
                for(int j=0;j<10;j++)paint();
                label??=words[i].Replace('/','-').Replace(':','-').TrimEnd('!');
                GD.Print($"{label} first {first:F1} ms, then {watch.Elapsed.TotalMilliseconds/10:F2} ms");
                frame.SavePng(Path.Combine(words[0],label+".png"));
                sheet.BlitRect(frame,Canvas.Window,new((i-1)%2*View.Width,(i-1)/2*View.Height));
            }
        }
        sheet.SavePng(Path.Combine(words[0],"sheet.png"));
        GetTree().Quit();
    }
    void BoutLook(string folder,string save,string hall,string[] wanted)
    {
        mill=null;titleActive=false;
        var film=Array.Find(wanted,w=>w.StartsWith("film:"))?.Split(':');
        var sheet=new Canvas(View.Width*2,View.Height*((wanted.Length+1)/2));
        for(int k=0;k<(film!=null?1:wanted.Length);k++){
            visit=Visit.Peek(save,hall,new(240,215),true);
            visit.Gear.Slots[Inventory.WeaponSlot]="sword";
            if(film==null && wanted[k].StartsWith("empty")){visit=Visit.Peek(save,hall,new(240,215),false);clock=7;Shot(k);continue;}
            var player=new BoutPlayer();
            // "Word:0.8!" shows a traveller who only stands there.
            bool idle=film==null && wanted[k].EndsWith('!');wanted[k]=wanted[k].TrimEnd('!');
            string name=wanted[k].Split(':')[0];
            float part=film==null && wanted[k].Contains(':')?float.Parse(wanted[k].Split(':')[1]):0;
            var bout=(Bout)visit.Challenge;
            // "After:3" is three seconds after the end.
            bool after=name=="After";
            clock=7;
            for(int i=0;i<60*150;i++){
                visit.Hero.ChangeHealth(9);
                if(film==null && !after)bout.Body.Life=Math.Max(bout.Body.Life,2);
                var (move,aim,attack)=player.Play(visit,1f/60);
                visit.Step(1f/60,idle?default:move,player.Use && !idle,attack:attack && !idle,aim:aim);
                clock+=1f/60;
                if(film!=null){
                    float now=i/60f,rate=float.Parse(film[3]);
                    if(now>=float.Parse(film[2]))break;
                    if(now>=float.Parse(film[1]) && i%(int)(60/rate)==0){Render();frame.SavePng(Path.Combine(folder,$"film-{i:00000}.png"));}
                    continue;
                }
                if(after?bout.Beaten && bout.After>=part:!bout.Beaten && bout.Scene.Name==name && bout.Scene.Part>=part){Shot(k);break;}
            }
        }
        if(film==null)sheet.SavePng(Path.Combine(folder,"sheet.png"));
        void Shot(int k)
        {
            Render();
            frame.SavePng(Path.Combine(folder,wanted[k].Replace(':','-')+".png"));
            sheet.BlitRect(frame,Canvas.Window,new(k%2*View.Width,k/2*View.Height));
        }
    }
}

public sealed partial class Visit
{
    // A trailing ? adds answers.
    internal void Voice(string who)
    {
        Speaker=who.TrimEnd('?').Replace('_',' ');
        Line="Make haste, before the storm takes what remains. We shall meet beyond the mountains.";
        if(who.EndsWith('?'))Options=new Reply[]{new("Where does the road lead?","Farther than it did."),new("I will be careful.","Good.")};
    }
    internal static Visit Peek(string save,string name,V? at,bool fight)
    {
        var v=Resume(save);
        v.Facing="s";
        v.Progress.Area="crossroads"; // The road home always passes here.
        if(name=="Lowering"){
            // Use +seconds to stop the leaf part way down.
            v.Map=Place.Green;v.Feet=at??new(800,345);v.Facing="e";
            v.Progress.BridgeDown=false;v.Next(Beat.Lowering);
            v.Follow(1);
            return v;
        }
        if(name is "Night" or "Rest"){
            // A whole night upstairs, or a rest that ends outside the tavern. Pick the moment with +seconds.
            v.Map=Place.Inn;v.Feet=new(240,138);v.Facing="n";v.Follow(1);
            if(name=="Night")v.SleepUpstairs(Beat.FirstDream,v.MorningAfter);else v.RestTillMorning();
            return v;
        }
        if(name is "Letter" or "Drawing" or "Credits" || Enum.TryParse<Beat>(name,out _)){
            Enum.TryParse(name,out Beat beat);
            v.Map=name=="Credits"?Place.Green:Place.Inn;
            v.Feet=name=="Credits"?new(385,330):new(240,200);
            v.Scene=name is "Letter" or "Drawing" or "Credits"?Beat.Free:beat;
            v.Unfolded=name=="Letter";v.ShowDrawing=name=="Drawing";v.Credits=name=="Credits";
            if(v.Unfolded || v.ShowDrawing)v.Voice(v.Unfolded?"Letter":"Pip");
            v.DreamFeet=at??new(240,212);
            v.Follow(1);
            return v;
        }
        if(name.StartsWith("Mill")){
            v.Map=Place.Mill;
            int room=int.Parse(name.Split(':')[1]),x=(int)(at?.X??240),y=(int)(at?.Y??200);
            // Some rooms have water in the middle: step sideways to the nearest floor.
            for(int i=1;at==null && i<200 && !MillRoute.OnFloor(room,x,y,true);i++)x=240+(i%2==0?i/2:-i/2-1);
            v.Mill.Restore(new(room,x,y,111,72,true));
            if(fight && room==4)v.Progress.RootsClear=false;
            v.EnterMillRoom();
            v.Follow(1);
            return v;
        }
        if(Enum.TryParse<Place>(name,out var place)){
            v.Map=place;
            v.Feet=at??place switch {
                Place.Bridge=>new(544,240),Place.Green=>new(385,330),Place.Inn=>new(240,250),
                Place.Riverside=>new(RiverCenter(900)+70,900),_=>new(240,200)};
            v.Follow(1);
            if(place==Place.Riverside){if(fight)v.Progress.BankClears=0;v.EnterRiver();}
            return v;
        }
        v.Map=Place.Country;
        v.Progress.Area=name;
        v.Progress.Visited.Add(name);
        if(v.Chamber!=null){
            if(fight)v.Progress.Clears.Remove(name);
            else v.Progress.Clears.Add(name);
            v.Feet=at??new(240,215);
            v.EnterHall();
            return v;
        }
        v.Feet=at??new(410,260);
        v.Hero.EnterEncounter(null,v.Feet,Array.IndexOf(Directions,v.Facing));
        v.EnterPatrol();
        v.Follow(1);
        return v;
    }
}
