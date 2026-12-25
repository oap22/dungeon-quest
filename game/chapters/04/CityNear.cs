using System;
using System.Collections.Generic;
using Godot;

// The tables stand low in the corners of the city, and some things stand nearer than they do.
internal partial class Stonework
{
    /// <summary>A thing of the painted district that is painted again over the chairs behind it.</summary>
    internal readonly record struct Near(Image Picture,int X,int Y,int Foot,int TreeX=0);
    /// <summary>Cut the nearer things out of the finished district. Each brings its own outline.</summary>
    internal static List<Near> Nearer(string area,bool restored,Image city,Image tree)
    {
        var found=new List<Near>();
        void Cut(int x,int y,int w,int h,int foot,int treeX,Action<Stonework> draw)
        {
            var mask=new Canvas(w,h,-x,-y);
            draw(new Stonework(mask,1,restored));
            var picture=Image.CreateEmpty(w,h,false,Image.Format.Rgba8);
            for(int j=0;j<h;j++)for(int i=0;i<w;i++)
                if(mask.GetPixel(x+i,y+j).A>.9f)picture.SetPixel(i,j,city.GetPixel(x+i,y+j));
            found.Add(new(picture,x,y,foot,treeX));
        }
        switch(area){
            case "market": Cut(146,346,114,40,420,0,s=>{s.Rect(148,349,108,26,Ink);s.Rect(151,370,102,20,Ink);});break;
            case "homes": Cut(190,344,64,80,420,222,s=>s.c.BlendRect(tree,new(0,0,64,80),new(190,344)));break;
            case "barracks":
                Cut(146,342,62,64,404,0,s=>s.RackShape(150,404,54));
                Cut(186,356,86,74,428,0,s=>{for(int j=0;j<58;j++){int r=3+36*j/58;s.Rect(228-r-1,370+j,2*r+3,1,Ink);}s.Rect(228,360,10,10,Ink);});
                break;
        }
        return found;
    }
    void RackShape(int x,int y,int w)
    {
        foreach(int d in new[]{0,w-4})Rect(x+d-1,y-38,6,39,Ink);
        for(int i=x+9;i<x+w-6;i+=10){Line(i,y-3,i+3,y-50,Ink,4);Rect(i+1,y-59,6,11,Ink);}
        foreach(int b in new[]{y-33,y-13})Rect(x-2,b-1,w+4,6,Ink);
    }
}

public partial class Room
{
    List<Stonework.Near> nearThings;
    Image nearCity;
    /// <summary>Everything that the painted street needs in each frame. Call it before the first stand is added.</summary>
    void CityStreet(Action<int,Action> stand)
    {
        CityMotion();
        if(nearCity!=landscape){nearCity=landscape;nearThings=Stonework.Nearer(visit.Progress.Area,visit.Progress.Blessed,landscape,art["tree"]);}
        foreach(var thing in nearThings)stand(thing.Foot,()=>{
            frame.BlendRect(thing.Picture,new(Vector2I.Zero,thing.Picture.GetSize()),new(thing.X-cx,thing.Y-cy));
            // The leaves went on moving under the copy.
            if(thing.TreeX>0)Rustle(new Stirring(Stir.Leaves,thing.TreeX,thing.Foot,0,0));
        });
    }

    /// <summary>The table after they have gone: a creased cloth, cold candles, and chairs pushed back.</summary>
    void ClearedTable(Visit.Supper table,int x,int y)
    {
        int half=table.Seats*17+4;
        frame.CastBlock(x-half,y,half*2,8,12);
        for(int i=0;i<table.Seats;i++)
            if(i==1)FallenChair(x-half+20+i*34,y-25);else EmptyChair(x-half+20+i*34,y-25,false);
        Box(x-half-1,y-27,half*2+3,28,"191527");
        string[] fold={"9a8a92","b3a29f","c9b8ac","dccbbb","c9b8ac","b3a29f"};
        for(int a=-half;a<=half;a++){
            int k=(a+half)%13;
            Box(x+a,y-26,1,17,a<-half+3?"fff4de":a>half-9?"dacab7":"e6d8c4");
            Box(x+a,y-9,1,8-(k==6?1:0),fold[k<2?0:k<4?1:k<6?2:k<8?3:k<11?4:5]);
        }
        // It lay folded in a cupboard. The creases did not iron out.
        for(int c=1;c<4;c++){int a=x-half+half*c/2;Box(a,y-25,1,15,"cbbba9");Box(a+1,y-25,1,15,"f8eedd");}
        for(int a=-half+3;a<half-2;a++)if((a+half)%23<19){Box(x+a,y-18,1,1,"d3c4b2");Box(x+a,y-17,1,1,"f1e6d5");}
        Box(x-half,y-26,half*2+1,1,"fff8ea");Box(x-half,y-10,half*2+1,1,"8c2f48");Box(x-half,y-4,half*2+1,1,"a8505c");
        for(int a=-half;a<=half;a++)for(int j=1;j<4;j++)frame.Tint(x+a+j,y+j,Canvas.Ink("12142b"),j<3?.42f:.22f);
        for(int i=0;i<table.Seats-1;i++){
            int a=x-half+37+i*34,low=i%2*3;
            Oval(a-3,y-14,4,2,"8a6448");Oval(a-3,y-15,4,1,"c98f42");
            Box(a-5,y-26+low,5,11-low,"191527");Box(a-4,y-25+low,3,10-low,"e2d6bd");Box(a-4,y-25+low,1,10-low,"ffffff");Box(a-2,y-22+low,1,4,"c3b49c");
            Box(a-3,y-28+low,1,3,"3a2c34");
        }
        for(int i=0;i<table.Seats;i++){
            int a=x-half+20+i*34,b=y+13+i*5%7;
            if(i==0)FallenChair(a,b);else EmptyChair(a,b,true);
        }
    }
    /// <param name="away">Its back is nearest, and hides the seat.</param>
    void EmptyChair(int x,int y,bool away)
    {
        const string ink="191527",lit="c98f66",wood="9a6448",low="6a4034";
        for(int j=0;j<2;j++)for(int i=-6;i<=9;i++)frame.Tint(x+i+j,y+j,Canvas.Ink("12142b"),.42f);
        int top=y-23;
        void Leg(int a,int from,string hue){Box(a-1,from,4,y-from+1,ink);Box(a,from,2,y-from,hue);}
        if(!away){
            Leg(x-6,top+2,lit);Leg(x+5,top+2,low);
            Rails();
            Box(x-8,y-10,17,8,ink);Box(x-7,y-9,15,4,"8c2f48");Box(x-7,y-9,15,1,"c4596a");Box(x+4,y-8,4,3,"6b2238");Box(x-7,y-5,15,2,wood);Box(x-7,y-5,9,1,lit);
            Leg(x-7,y-3,lit);Leg(x+6,y-3,low);
            return;
        }
        // The seat shows between the rails.
        Box(x-6,y-11,13,5,"5a1c32");Box(x-6,y-11,13,1,"8c2f48");Box(x-6,y-6,13,1,ink);
        Leg(x-6,top+2,lit);Leg(x+5,top+2,low);
        Rails();
        Box(x-5,y-8,11,3,ink);Box(x-5,y-7,11,1,wood);

        void Rails()
        {
            Box(x-8,top-1,17,6,ink);Box(x-7,top,15,4,wood);Box(x-7,top,15,1,"e6b07c");Box(x-7,top,2,4,lit);Box(x+5,top,3,4,low);Box(x-2,top+2,4,1,low);
            Box(x-4,top+7,9,4,ink);Box(x-4,top+8,9,2,wood);Box(x-4,top+8,5,1,lit);
        }
    }
    /// <summary>It lies on its side: the back to the left, the seat on edge, and two legs in the air.</summary>
    void FallenChair(int x,int y)
    {
        const string ink="191527",lit="c98f66",wood="9a6448",low="6a4034";
        for(int j=0;j<3;j++)for(int i=-14;i<=11;i++)frame.Tint(x+i+j,y+j-1,Canvas.Ink("12142b"),.4f);
        // Posts and rails of the back
        Box(x-15,y-12,15,4,ink);Box(x-15,y-4,15,4,ink);Box(x-15,y-12,5,12,ink);Box(x-7,y-12,4,12,ink);
        Box(x-14,y-11,14,2,lit);Box(x-14,y-11,14,1,"e6b07c");Box(x-14,y-3,14,2,low);Box(x-14,y-9,3,6,wood);Box(x-14,y-9,1,6,lit);Box(x-6,y-9,2,6,wood);
        // The seat, seen from its edge
        Box(x-1,y-14,6,15,ink);Box(x,y-13,2,13,"8c2f48");Box(x,y-13,1,13,"c4596a");Box(x+2,y-13,2,13,wood);Box(x+2,y-13,1,6,lit);
        // The legs point away and a little up.
        for(int i=0;i<8;i++){int up=i/3;Box(x+4+i,y-13-up,2,4,ink);Box(x+4+i,y-5-up,2,4,ink);}
        for(int i=0;i<8;i++){int up=i/3;Box(x+4+i,y-12-up,1,2,i<7?lit:"e6b07c");Box(x+4+i,y-4-up,1,2,low);}
    }
}
