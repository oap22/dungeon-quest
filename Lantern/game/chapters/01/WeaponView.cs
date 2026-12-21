using Godot;
using System;

public partial class Room
{
    // Call after the traveller and room are drawn. The signature is a readable
    // short-lived ground effect; authored wielded sprites remain Outfit's job.
    void DrawSignature()
    {
        var hero=visit.Hero;
        if(hero.SpecialTime<=0)return;
        int x=(int)Math.Round(visit.Feet.X-visit.Camera.X)+cx;
        int y=(int)Math.Round(visit.Feet.Y-visit.Camera.Y)+cy-27;
        float p=Math.Clamp(hero.SpecialProgress,0,1);
        float fade=Math.Clamp(hero.SpecialTime*2.6f,.15f,1);
        float angle=hero.SpecialFacing*MathF.PI/4;
        int dx=(int)Math.Round(Math.Cos(angle)*18),dy=(int)Math.Round(Math.Sin(angle)*18);
        string light=hero.SpecialKind switch{"winter"=>"a7eaff","thornlash"=>"7edd83","sting"=>"b8df62",
            "starfall"=>"c6aaff","dawnbringer"=>"ffe37e","fang"=>"a9f4ec",_=>"e9f4ff"};
        void Ray(float a,int length,string color,int width=2)
        {
            int ex=x+(int)Math.Round(Math.Cos(a)*length),ey=y+(int)Math.Round(Math.Sin(a)*length);
            Stroke(x,y,ex,ey,width,color);
        }
        switch(hero.SpecialKind)
        {
            case "crescent":
                for(int i=0;i<7;i++){float a=angle-MathF.PI/2+i*MathF.PI/6;Box(x+(int)(Math.Cos(a)*24),y+(int)(Math.Sin(a)*24),3,3,"ffbd7d");}
                Ring(new(x+dx,y+dy),14+16*p,"ffc27d"); break;
            case "trident":
                Ray(angle,42,"55dff4",3); Ray(angle-.22f,38,"baf8ff");Ray(angle+.22f,38,"baf8ff");break;
            case "winter": Ray(angle,48,light,3);for(int i=-1;i<=1;i++)Stroke(x+dx*i,y+dy*i,x+dx*i+dy/2,y+dy*i-dx/2,2,"eaffff");break;
            case "saber": case "fang":
                Ring(new(x,y),14+18*p,light);Ray(angle,24,"fff4c4",2);break;
            case "rapier":
                Ring(new(x,y),16,"fff1bd");Ray(angle,35,"ffffff",2);break;
            case "thornlash":
                Stroke(x-dx,y-dy,x+dx*3,y+dy*3,3,light);for(int i=1;i<5;i++)Box(x+dx*i/2-dy/5,y+dy*i/2+dx/5,3,3,"c3ee86");break;
            case "maul":
                Ring(new(x,y),10+18*p,"ff9951");Ring(new(x,y),5+10*p,"ffdc7b");break;
            case "sting":
                Ray(angle,22,light,2);for(int i=0;i<5;i++)Box(x+dx+i*2,y+dy-i*3,2,2,"e4ff8a");break;
            case "starfall":
                Ray(angle,45,light,2);for(int i=0;i<5;i++) {float a=angle+(i-2)*.16f;Ring(new(x+(int)(Math.Cos(a)*32),y+(int)(Math.Sin(a)*32)),3,"fff0bd");}break;
            case "dawnbringer":
                Ring(new(x+dx,y+dy),11+18*p,"ffe27b");Ray(angle,40,"fff5be",3);break;
            default: Ring(new(x,y),12+16*p,light);break;
        }
        _=fade; // all marks are intentionally high-contrast against rain and floor.
    }
}
