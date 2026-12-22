using System;

public partial class Room
{
    const float GoalSeconds=7;
    string goalShown="";
    Visit goalVisit;
    float goalSince=-1;
    /// <summary>When the goal changes, or a journey is loaded, the new goal lies along the bottom for a while.</summary>
    void GoalBanner()
    {
        if(visit.Memory || !visit.Progress.FirstDream || visit.Progress.SecondDream)return;
        string goal=visit.Goal.Note??"";
        if(goal!=goalShown || visit!=goalVisit){goalShown=goal;goalVisit=visit;goalSince=-1;}
        // Wait for a quiet moment. A talk covers the same place, and a fight needs the whole floor.
        if(goal=="" || visit.Locked || visit.LockedIn)return;
        if(goalSince<0 || clock<goalSince)goalSince=clock;
        float age=clock-goalSince;
        if(age>=GoalSeconds)return;
        var lines=Wrap(goal,300);
        int w=0;
        foreach(var line in lines)w=Math.Max(w,Width(line));
        w=Math.Max(w,Width("Next"))+28;
        // Leave the bottom row to the button prompt.
        int h=lines.Count*12+21,slide=(int)(26*Math.Max(0,Math.Max(1-age*4,(age-GoalSeconds)*4+1)));
        int x=240-w/2,y=View.Bottom-h-(visit.Target!=""?30:8)+slide*2;
        frame.Contact(240,y+h+1,w/2,3,.4f);
        Plaque(x,y,w,h,"b98a52");
        Box(x+2,y+2,w-4,1,"5a3a3a");
        Diamond(x+13,y+11,"ffd48a");
        Label("Next",x+22,y+7,"gold");
        for(int i=0;i<lines.Count;i++)Label(lines[i],x+14,y+19+i*12);
    }
}
