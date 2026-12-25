using Godot;
using System;

public partial class Room
{
    // Gold or red light circles the traveller, then a label names the gift.
    // An item or a boon is held overhead with its name and one line on what it does.
    static readonly string[] LifeInk={"fff6d0","ffb06a","d8485a"},CoinInk={"fff3b8","ffd25e","c98a2c"},HeartInk={"ffd0c8","fd5a55","a52342"},FindInk={"f2fbff","9fd6f0","4f86b0"};
    void DrawRewards(int x,int y,bool front)
    {
        if(visit.Rewards.Count==0)return;
        int lines=0,row=0;
        Span<(int X,int Y,int Size,int Tone)> sparks=stackalloc (int,int,int,int)[60];
        foreach(var gift in visit.Rewards){
            float t=gift.Age/gift.Seconds,fade=Math.Clamp((1-t)*4,0,1);
            bool life=gift.Kind.StartsWith("life-");
            string[] ink=life?LifeInk:gift.Kind switch{"coin"=>CoinInk,"heart"=>HeartInk,_=>FindInk};
            string edge=gift.Kind=="coin"?"6b3d14":gift.Kind=="heart" || life?"4a1026":"1c3350";
            // Two passes: a dark edge keeps the light readable on grass and sand.
            int count=0;
            for(int arm=0;arm<3;arm++)for(int k=19;k>=0;k--){
                float turn=gift.Age*7+arm*MathF.Tau/3-k*.085f+row*.6f,deep=MathF.Sin(turn);
                if(deep>0!=front || k>19*fade)continue;
                float radius=24-4*t,rise=3+40*Math.Clamp(t*1.2f,0,1)-k*.45f;
                int size=k<3?4:k<9?3:k<15?2:1;
                sparks[count++]=(x+(int)(MathF.Cos(turn)*radius)-size/2,y-(int)rise+(int)(deep*8)-size/2,size,k<3?0:k<10?1:2);
            }
            uint dark=Canvas.Bits(edge);
            foreach(var (a,b,size,_) in sparks[..count])frame.FillRect(a-1,b-1,size+2,size+2,dark);
            foreach(var (a,b,size,tone) in sparks[..count])Box(a,b,size,size,ink[tone]);
            row++;
            if(!front)continue;
            if(t<.5f)frame.Glow(x,y-20,30,30,Canvas.Ink(ink[1]),.5f*(1-t*2));
            int lift=(int)(9*Math.Min(1,gift.Age*2.4f)),top=y-66-lift-lines;
            if(gift.Small){
                string words="+"+gift.Amount;
                int w=Width(words),left=x-(w+16)/2;
                if(fade>.35f){
                    Plaque(left-4,top-4,w+23,16,ink[2]);
                    if(gift.Kind=="heart"){
                        Box(left,top,4,4,"fd5a55");Box(left+5,top,4,4,"fd5a55");
                        for(int j=0;j<5;j++)Box(left+j,top+3+j,9-j*2,1,"fd5a55");
                        Box(left+1,top+1,2,1,"ffd0c8");
                    }else{Oval(left+4,top+4,4,4,"c98a2c");Oval(left+4,top+4,3,3,"ffd25e");Box(left+3,top+2,1,4,"fff3b8");}
                    Label(words,left+14,top,"gold");
                }
                lines+=17;
            }else{
                string name=gift.Title!=""?gift.Title:Inventory.Name(gift.Kind),effect=gift.Title!=""?gift.Effect:Inventory.Description(gift.Kind);
                int w=Math.Max(Width(name),Width(effect))+40;
                // The words stay inside the window when the find lies near a wall.
                int left=Math.Clamp(x-w/2,View.Left+6,View.Right-6-w),high=Math.Max(View.Top+6,top-19);
                if(fade>.35f){
                    Plaque(left,high,w,30,ink[2]);
                    Box(left+3,high+3,24,24,"171019");
                    ItemIcons.Draw(frame,gift.Kind,left+15,high+15);
                    Label(name,left+32,high+5,"gold");
                    Label(effect,left+32,high+17);
                }
                // The first find is raised in both hands.
                if(lines==0 && gift.Raised){
                    int hold=y-44-lift;
                    frame.Glow(x,hold,24,20,Canvas.Ink("fff0b8"),.4f);
                    ItemIcons.Draw(frame,gift.Kind,x,hold);
                }
                lines+=33;
            }
        }
    }
    void Plaque(int x,int y,int w,int h,string rim)
    {
        Box(x,y,w,h,"2f1f24");Box(x+1,y+1,w-2,h-2,rim);Box(x+2,y+2,w-4,h-4,"2a1826");
    }
}
