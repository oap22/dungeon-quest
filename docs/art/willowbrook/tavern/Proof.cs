using Godot;
using System;
using V=System.Numerics.Vector2;
using static Visit;

public partial class Room
{
    void Proof(string root)
    {
        void Check(bool ok,string name){
            if(!ok)throw new Exception($"{name} {visit.Map} {visit.Scene} {visit.Feet} {visit.Line} target {visit.Target}");
        }
        void Save(string name){
            Render();
            using var image=(Image)frame.Duplicate();
            image.Resize(960,540,Image.Interpolation.Nearest);
            Check(image.SavePng(root+"proof/"+name+".png")==Error.Ok,name);
        }
        void Run(int ticks,V move=default){
            for(int i=0;i<ticks;i++){
                clock+=1f/60;
                visit.Step(1f/60,move,false);
            }
        }
        bool eastClip=false,westClip=false,doorClip=false;
        void FinishTravel(){
            if(!visit.Transitioning)return;
            bool slide=visit.Sliding,east=visit.Map==Place.Bridge;
            bool capture=slide?(east?!eastClip:!westClip):!doorClip;
            string name=slide?(east?"East":"West"):"Door";
            var from=visit.Map;
            int ticks=0;
            while(visit.Transitioning && ticks<60){
                Check(visit.Locked,"Travel input lock");
                if(capture){
                    Render();
                    if(ticks%2==0)Check(frame.SavePng(root+"proof/"+name+ticks/2+".png")==Error.Ok,name);
                }
                var old=visit.Map;
                Run(1);
                if(!slide && old!=visit.Map){
                    Render();
                    Check(visit.Darkness==1 && frame.GetPixel(240,138).R==0,"Door changes under black");
                }
                ticks++;
            }
            Check(!visit.Transitioning && from!=visit.Map,"Arrived");
            if(!slide)doorClip=true;
            else if(east)eastClip=true;
            else westClip=true;
        }
        void Press(int choose=0){
            visit.Step(1f/60,V.Zero,true,choose);
            FinishTravel();
        }
        void Walk(float x,float y){
            var d=new V(x,y)-visit.Feet;
            int steps=(int)Math.Round(d.Length()*60/92);
            for(int i=0;i<steps && !visit.Transitioning;i++)Run(1,V.Normalize(d));
            FinishTravel();
        }
        bool captureGreeting=true;
        void Start(){
            visit=new();clock=0;
            Run(300,V.UnitX);Check(visit.Speaker=="Bram","Pip");
            Press();Run(80);Check(visit.Speaker=="Nella","Overheard");Save("Outside");
            for(int i=0;i<5;i++)Press();
            Check(visit.Scene==Beat.NellaApproach && visit.Line=="","Nella notices traveller");
            var start=visit.Feet;
            for(int i=0;i<166;i++){
                if(i==31){
                    Check(visit.Scene==Beat.Greeting && visit.Speaker=="Nella" &&
                        visit.Line.Contains("unfamiliar faces") && visit.NellaFeet==new V(444,235),
                        "Face traveller before greeting");
                    if(captureGreeting)Save("Nella");
                }
                if(i==64 || i==122)Press();
                if(i==122)Check(visit.Scene==Beat.Part && visit.NellaFeet==new V(444,235),"Leave from greeting spot");
                if(captureGreeting){
                    Render();
                    Check(frame.SavePng(root+"proof/nellaWalk"+i+".png")==Error.Ok,"Nella clip");
                }
                Run(4,i<25?V.UnitX:V.Zero);
                Check(visit.Feet==start,"Hold traveller");
            }
            captureGreeting=false;
            Check(!visit.Locked && visit.Target=="","Handoff");
        }
        void Inn(int count,int reply){
            Walk(545,235); Render(); Check(visit.Target=="Tavern","Door");Press();
            Run(34);Save("Greeting");Run(158,V.UnitX);
            Check(visit.Speaker=="Bram"&&visit.Feet==new V(240,138),"Auto walk");
            Save("Welcome");Press();
            Check(visit.Options.Length==count,"Bram choices");
            Save(count==3?"Direct":"Informed");Press(reply);Save("Response");Press();Save("Tip");Press();
            Run(90);Save("Hold");
            Check(visit.Scene==Beat.Hold,"Pan");
            Run(200);
            Check(!visit.Locked&&visit.Camera==V.Zero,"Return");
            Walk(277,138);Check(visit.Feet.X<262 && !visit.Locked,"Bar stool");
            Walk(240,138);Walk(240,300);Walk(600,300);Walk(600,138);Run(32);
            Check(visit.Target=="Stranger" && visit.Line=="","Outline");
            Save("Outline");Press();Save("First");Press();
            Check(visit.Options.Length==count,"Stranger choices");Save("Questions");Press(reply);
            Press();Press();Press();Press();Save("Offer");
            Check(visit.Line.Contains("piqued"),"Offer");Press();Press();Press();
            Check(visit.Scene==Beat.Depart && visit.StrangerFeet==new V(600,103),"Rise from seat");
            var previous=visit.StrangerFeet;
            for(int tick=1;tick<=552;tick++){
                Run(1);
                if(visit.Scene!=Beat.Depart)continue;
                var feet=visit.StrangerFeet;
                Check(V.Distance(previous,feet)<2,"Continuous glide");
                Check(feet.Y<=103 || feet.Y>=130 || feet.X<=548,"Clear the table");
                previous=feet;
                if(count!=3)continue;
                if(tick==22)Save("Rise");
                if(tick==71)Save("Clear");
                if(tick==171)Save("Depart");
                if(tick%4==0 && tick<=540){
                    Render();
                    Check(frame.SavePng(root+"proof/glide"+(tick/4-1)+".png")==Error.Ok,"Glide");
                }
            }
            Check(visit.Quest&&!visit.Locked,"Journal");
            visit.Step(.01f,V.Zero,false,0,true);Save("Journal");Press();
        }
        void Blocked(Place map,params (int x,int y)[] points){
            foreach(var (x,y) in points)
                Check(!Walkable(map,new V(x,y)),$"Unexpected path at {map} {x},{y}");
        }
        Blocked(Place.Green,
            (190,240),(134,289),(590,248),(201,491), // shops and bread stand
            (61,253),(310,229),(682,205),(55,525),(330,470),(762,470),
            (537,430),(698,403),(691,501), // stalls and cart
            (83,72),(271,115),(333,154),(470,154),(723,154), // irrigation
            (137,579),(210,590),(283,597),(150,616),(261,616));
        Blocked(Place.Bridge,(220,201),(220,262),(463,195),(623,202));
        Blocked(Place.Inn,(240,105),(80,200),(404,184),(-121,212),(-121,280),
            (33,246),(164,246),(325,246),(447,246),(511,246),(638,246),(190,350));
        Check(Walkable(Place.Bridge,new(544,201)) && Walkable(Place.Green,new(387,154))
              && Walkable(Place.Green,new(260,600)),"Door, footbridge and occupied pier terrain");
        // Check every legal foot position along the southern bank against the art.
        // The river is blue-green here. The deck and land are brown or green.
        int shoreSamples=0;
        for(int y=534;y<640;y++)for(int x=0;x<800;x++){
            if(!Walkable(Place.Green,new V(x,y)))continue;
            for(int dx=-5;dx<=5;dx++){
                Color pixel=art["meadow"].GetPixel(x+dx,y);
                if(pixel.B>pixel.R+.04f && pixel.G>pixel.R)
                    Check(false,$"Water underfoot at {x},{y} offset {dx}");
            }
            shoreSamples++;
        }
        Check(shoreSamples>20000,"Shore accessible");
        GD.Print($"Checked {shoreSamples} shoreline and dock positions");
        Check(metrics.ContainsKey('&') && Width("…")==Width("?"),"Sign font and fallback");
        Label("…",10,10);
        foreach(var tree in Visit.Trees){
            Check(!Walkable(Place.Green,tree) && Walkable(Place.Green,tree-new V(0,28)),"Trunk only");
        }
        Start();Walk(44,235);Walk(44,122);Walk(83,122);
        Check(visit.Feet.Y<124 && visit.Feet.X>81,"Behind west willow");
        Start();Walk(406,124);Walk(367,124);Run(25);Save("Willow");
        Check(visit.Feet.Y<125 && visit.Feet.X<370,"Behind east willow");
        Start();Walk(720,235);Walk(330,337);Run(100,V.UnitY);
        Check(visit.Feet.Y>462 && visit.Feet.Y<465,"Tree above river path");
        Walk(330,450);Run(25);Save("Leaves");
        Walk(370,450);Check(visit.Feet.X>368,"Cross behind trunk");
        Walk(370,344);Walk(530,344);Run(90,V.UnitY);
        Check(visit.Feet.Y>362 && visit.Feet.Y<366,"Market canopy");
        Walk(530,340);Walk(587,340);Run(80,-V.UnitY);
        Check(visit.Feet.Y>272 && visit.Feet.Y<275,"Apothecary wall");
        Walk(587,340);Walk(638,340);Run(150,-V.UnitY);
        Check(visit.Feet.Y>175 && visit.Feet.Y<178,"East side of farm channel");
        Start();Walk(720,235);Walk(382,337);Walk(382,518);Walk(207,518);Run(70,V.UnitY);
        Check(visit.Feet.Y>=555 && visit.Feet.Y<=561,"Gap between piers");
        Walk(153,555);Run(60,V.UnitY);
        Check(visit.Feet.Y>=605 && visit.Feet.Y<=610,"Left pier end");
        Run(60,V.UnitX);Check(visit.Feet.X<=166,"Pier side");
        Walk(153,537);Walk(261,537);Walk(261,592);
        Check(visit.Feet.Y>546 && visit.Feet.Y<=550 && !visit.Locked,"Dock resident blocks contact");
        Run(60,V.UnitY);Check(visit.Feet.Y<=550,"Held input at dock");Save("Dock");
        Start();
        Walk(406,254);Walk(470,254);Render();
        Check(visit.Target=="Pip","Pip in reach");
        Walk(491,254);Check(visit.Feet.X<=473 && !visit.Locked,"Pip solid");
        Walk(470,230);Walk(545,230);Render();
        Check(!visit.Locked && visit.Feet.X>540,"Walk past Pip");
        Walk(470,230);Walk(470,254);Press();Render();
        Check(visit.Speaker=="Pip","Opt in to talking");
        Press();Check(!visit.Locked,"Finish talking");
        Walk(470,230);Inn(3,1);
        Check(visit.Notes.Length==3,"No extra notes");
        Walk(600,300);Walk(240,300);Walk(240,363);
        Check(visit.Map==Place.Bridge,"Exit");
        Press();Check(visit.Map==Place.Inn && !visit.Locked && visit.Quest,"No second introduction");
        Walk(240,185);Walk(324,185);Check(visit.Feet.X>304,"Reach server lane");
        for(int i=0;i<430;i++){
            Run(1);
            Check(V.Distance(visit.Feet,new V(324,visit.ServerY))>=18,"Server yields");
        }
        Walk(240,185);Walk(240,285);Check(visit.Feet.Y>280,"Leave server lane");
        Start();Walk(720,235);Walk(163,337);Press();Press();Press();
        Walk(0,337);Inn(4,0);
        Check(visit.Notes.Length==4,"Only the bakery note");
        Start();Walk(720,235);Check(visit.Map==Place.Green,"Green");
        Walk(163,337);Run(30);Check(visit.Target=="Nella","Baker");Save("Bakery");
        Walk(163,285);Check(!visit.Locked && visit.Feet.Y>=323,"Nella solid");Walk(163,337);
        Press();Press();Press();Check(visit.Known==Clue.Bread,"Bread");
        Walk(387,337);Walk(387,126);Run(32);Check(visit.Target=="Farmer","Farmer");Save("Fields");
        Walk(387,89);Check(!visit.Locked && visit.Feet.Y>=121,"Farmer solid");Walk(387,126);
        Press();Press();Press();Walk(424,126);Check(visit.Target=="Wheat","Wheat");Press();Press();
        Check(visit.Known==(Clue.Bread|Clue.Water|Clue.Wheat),"All clues");
        Walk(387,126);Walk(387,337);Walk(0,337);
        Check(visit.Map==Place.Bridge,"Back");Inn(6,1);
        Walk(600,300);Walk(240,300);Walk(240,317);Walk(-25,317);Walk(-25,249);Walk(-120,249);Run(60);
        Check(visit.Camera.X< -210,"Snug");Save("Snug");
        Start();Walk(545,235);Press();
        for(int i=0;i<156;i++){
            if(i==51||i==68||i==82||i==101)Press();
            Run(5);
            Render();
            Check(frame.SavePng(root+"proof/raw"+i+".png")==Error.Ok,"Capture");
            if(visit.Scene==Beat.Hold){
                for(int y=59;y<=62;y++)for(int x=407;x<=409;x++)
                    Check(frame.GetPixel(x,y).ToHtml(false)=="060713","Hood");
            }
        }
        Check(visit.Scene==Beat.Free && !visit.Locked,"Camera release");
        Check(eastClip && westClip && doorClip,"Both slide directions and fade");
        GD.Print("PASS Nella greeting and handoff, slides, fades, terrain, docks, NPCs, direct and informed routes, conversation, pan, departure, journal, snug");
        GetTree().Quit();
    }
}
