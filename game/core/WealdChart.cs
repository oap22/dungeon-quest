using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Land=Visit.Land;

// The traveller's chart: every place reached, its neighbours, and the roads between them.
public partial class Room
{
    static readonly Rect2I Paper=new(44,62,392,144);
    const int Across=66,Up=35,NameWidth=Across+2;
    Canvas chartSheet;
    string chartKey="";
    void DrawRegion()
    {
        // The drawing only changes when the traveller does, so keep it while the page is open.
        var p=visit.Progress;
        string key=$"{visit.ChartPlace} {string.Join(',',p.Visited)} {p.SecondDream} {p.RegionMap} {p.FirstDream} {p.BankClears>0} {p.MillVisits>0} {visit.Mill.Map}";
        Chart(key,chartKey!=key || chartSheet==null);
        Hint(("B","Backspace","Close"));
        Pin(246,231);TextAt(255,225,"You are here");
        Ink(new(346,227,9,9),"4a2c28");Ink(new(347,228,7,7),"d2ae72");TextAt(359,225,"Not visited");
    }
    protected override void LayChart(string key,bool fresh)
    {
        var whole=new Rect2I(40,58,400,152);
        if(!fresh){board.BlitRect(chartSheet,new(Vector2I.Zero,whole.Size),whole.Position);return;}
        DrawChart(whole);
        chartSheet??=new Canvas(whole.Size.X,whole.Size.Y);
        chartSheet.BlitRect(board,whole,Vector2I.Zero);
        chartKey=key;
    }
    void DrawChart(Rect2I whole)
    {
        Rim(whole,"ac713f","211925");
        Parchment(Paper);
        var roads=visit.Roads();
        var known=roads.SelectMany(r=>new[]{r.From,r.To}).Append(visit.ChartPlace).Distinct().ToArray();
        // Follow the traveller, but never show more empty paper than needed.
        int Middle(Func<string,int> along,int here,int size,int margin)
        {
            int low=known.Min(along)-margin,high=known.Max(along)+margin;
            return high-low<=size?(low+high)/2:Math.Clamp(here,low+size/2,high-size/2);
        }
        int PlaceX(string id)=>Visit.Spots[id].X*Across;
        int PlaceY(string id)=>Visit.Spots[id].Y*Up;
        int ox=Paper.GetCenter().X-Middle(PlaceX,PlaceX(visit.ChartPlace),Paper.Size.X-12,34);
        int oy=Paper.GetCenter().Y-6-Middle(PlaceY,PlaceY(visit.ChartPlace),Paper.Size.Y-22,8);
        Vector2I At(string id)=>new(ox+PlaceX(id),oy+PlaceY(id));
        var view=Paper.Grow(-4);
        void Dot(int x,int y,int w,int h,string color)
        {
            var part=view.Intersection(new(x,y,w,h));
            if(part.Size.X>0 && part.Size.Y>0)Ink(part,color);
        }
        var busy=new List<Rect2I>();
        void Trail(Vector2I a,Vector2I b,bool seen,bool tunnel)
        {
            int n=Math.Max(1,Math.Max(Math.Abs(b.X-a.X),Math.Abs(b.Y-a.Y)));
            // Roads bend a little, as if drawn by hand.
            for(int pass=0;pass<2;pass++)for(int i=0;i<=n;i++){
                float t=i/(float)n,sway=3*MathF.Sin(t*MathF.PI*2)*MathF.Min(1,n/40f);
                bool flat=Math.Abs(b.X-a.X)>Math.Abs(b.Y-a.Y);
                int x=(int)MathF.Round(a.X+(b.X-a.X)*t+(flat?0:sway)),y=(int)MathF.Round(a.Y+(b.Y-a.Y)*t+(flat?sway:0));
                if(i%6==0)busy.Add(new(x-5,y-6,10,14));
                if(tunnel?i%7>3:!seen && i%5>2)continue;
                if(pass==0){if(seen)Dot(x-1,y-1,4,4,"8a5a35");}
                else Dot(x,y,2,2,seen?"f6dda2":"a57c4e");
            }
        }
        foreach(var road in roads){
            Vector2I a=At(road.From),b=At(road.To);
            bool seen=visit.Reached(road.From) && visit.Reached(road.To);
            if(road.From is "walls" && road.To=="junction" || road.To=="walls" && road.From=="junction"){
                // The old passage runs under the desert and comes up at the city wall.
                var (gate,wall)=(At("junction"),At("walls"));
                var turn=new Vector2I(wall.X,gate.Y);
                Trail(gate,turn,seen,true);Trail(turn,wall,seen,true);
            }else Trail(a,b,seen,false);
        }
        foreach(var road in roads)if(visit.Cut(road)){
            // Stones lie across the shut road.
            var p=(At("crossroads")+At("junction"))/2;
            p.Y=At("crossroads").Y-28;
            busy.Add(new(p.X-14,p.Y-9,60,18));
            foreach(var (i,j,r) in new[]{(-8,2,4),(7,2,4),(0,-2,5),(-3,4,3),(4,4,3)})
                for(int k=0;k<=r;k++){int half=r-k*k/(r+1);Dot(p.X+i-half-1,p.Y+j-k,2*half+3,1,"4a3a3c");Dot(p.X+i-half,p.Y+j-k,2*half,1,k>r/2?"b0a096":"85767a");}
            Name("Rockslide",p.X+15,p.Y-4,"dark",false);
        }
        // Keep names and places clear before the land is filled in.
        foreach(string id in known){
            var p=At(id);
            busy.Add(new(p.X-12,p.Y-12,24,24));
            var lines=Wrap(Visit.Spots[id].Name,NameWidth);
            for(int i=0;i<lines.Count;i++)busy.Add(new(p.X-Width(lines[i])/2-2,p.Y+8+i*9,Width(lines[i])+4,10));
        }
        int west=known.Min(id=>Visit.Spots[id].X)-2,east=known.Max(id=>Visit.Spots[id].X)+2;
        int north=known.Min(id=>Visit.Spots[id].Y)-2,south=known.Max(id=>Visit.Spots[id].Y)+2;
        for(int r=north*3;r<=south*3;r++)for(int c=west*4;c<=east*4;c++){
            int hash=Math.Abs(c*73856093^r*19349663)%97;
            int x=ox+c*Across/4+hash%9-4,y=oy+r*Up/3+hash%5-2;
            var spot=new Rect2I(x-7,y-9,14,12);
            if(!view.Encloses(spot) || busy.Exists(b=>b.Intersects(spot)))continue;
            // The nearest known place decides what grows here.
            string near=known.MinBy(id=>{var p=At(id)-new Vector2I(x,y);return p.X*p.X+p.Y*p.Y*2;});
            var away=At(near)-new Vector2I(x,y);
            if(Math.Abs(away.X)>Across || Math.Abs(away.Y)>Up*5/4 || hash%5==0)continue;
            Scenery(Visit.Spots[near].Land,x,y,hash,visit.Reached(near));
        }
        void Scenery(Land land,int x,int y,int pick,bool seen)
        {
            string ink=seen?"7a5236":"b58f5f",fill=seen?land switch{Land.Forest=>"7d8f4e",Land.Peak=>"a08a7c",Land.Coast=>"6d9a9c",Land.Sand=>"d99a55",Land.Snow=>"dfe3dc",Land.City=>"8f8290",_=>"b99a4a"}:"c9a467";
            switch(land){
                case Land.Forest:
                    Dot(x,y,1,3,ink);
                    if(pick%2==0)for(int i=0;i<8;i++)Dot(x-i/2,y-8+i,i/2*2+1,1,i%3==2?ink:fill);
                    else {Dot(x-3,y-6,7,6,ink);Dot(x-2,y-7,5,7,ink);Dot(x-2,y-6,5,4,fill);}
                    break;
                case Land.Peak or Land.Snow when land==Land.Peak || pick%3==0:
                    for(int i=0;i<9;i++){Dot(x-i*2/3-1,y-7+i,i*4/3+3,1,ink);Dot(x-i*2/3,y-7+i,i*2/3+1,1,i<3?"f2ead6":fill);if(i>2)Dot(x+1,y-7+i,i*2/3,1,seen?"7d6a62":"b99468");}
                    break;
                case Land.Snow:
                    Dot(x,y,1,3,ink);for(int i=0;i<7;i++)Dot(x-i/2,y-7+i,i/2*2+1,1,i%3==2?ink:fill);
                    break;
                case Land.Coast:
                    for(int k=0;k<2;k++)foreach(int i in new[]{0,1,2,3,4,5,6,7,8,9})Dot(x-5+i+k*2,y-4+k*5+(i%5 is 1 or 2?-1:0),1,1,fill);
                    break;
                case Land.Sand:
                    for(int i=0;i<12;i++)Dot(x-6+i,y-(int)(4*MathF.Sin(i*MathF.PI/11)),1,2,i>6?ink:fill);
                    break;
                case Land.City:
                    Dot(x-4,y-7,8,8,ink);Dot(x-3,y-6,6,7,fill);foreach(int i in new[]{-4,-1,2})Dot(x+i,y-9,2,2,ink);Dot(x-1,y-2,2,3,ink);
                    break;
                default:
                    for(int i=-2;i<=2;i++){Dot(x+i*2,y-3+Math.Abs(i),1,4-Math.Abs(i),ink);Dot(x+i*2,y-5+Math.Abs(i),1,2,fill);}
                    break;
            }
        }
        // The river divides Willowbrook from the trade road.
        if(known.Contains("crossroads"))for(int x=view.Position.X;x<view.End.X;x++){
            int y=oy-Up/2+7+(int)(2*MathF.Sin(x*.09f));
            if(busy.Exists(b=>b.HasPoint(new(x,y)) && b.Size.X>12))continue;
            Dot(x,y-1,1,4,"5b8790");Dot(x,y,1,1,"a6cbc6");
        }
        void Name(string text,int x,int y,string color,bool middle=true)
        {
            int w=Width(text),a=middle?x-w/2:x;
            if(!view.Encloses(new(a,y,w,9)))return;
            // Bare paper behind the letters keeps roads out of them.
            Ink(new(a-1,y,w+1,9),"dcb676");
            PrintOn(board,text,a,y,color);
        }
        foreach(string id in known){
            var p=At(id);
            bool seen=visit.Reached(id);
            var lines=Wrap(Visit.Spots[id].Name,NameWidth);
            // A place whose name would be cut waits past the edge. Its road still leads there.
            int half=Math.Max(9,lines.Max(Width)/2);
            if(id!=visit.ChartPlace && !view.Encloses(new(p.X-half,p.Y-9,half*2,17+lines.Count*9)))continue;
            Mark(id,p.X,p.Y,seen);
            for(int i=0;i<lines.Count;i++)Name(lines[i],p.X,p.Y+8+i*9,seen?"dark":"faint");
        }
        void Mark(string id,int x,int y,bool seen)
        {
            string ink=seen?"4a2c28":"a57c4e",wall=seen?"f2d590":"d2ae72",roof=seen?"b4452f":"bd9058";
            if(Visit.Settled(id))foreach(var (i,j) in new[]{(-6,1),(6,1),(0,-3)}){
                Dot(x+i-4,y+j-2,9,8,ink);Dot(x+i-3,y+j-1,7,6,wall);
                for(int k=0;k<5;k++)Dot(x+i-k-1,y+j-6+k,2*k+3,1,k==4?ink:k==0?ink:roof);
                Dot(x+i-1,y+j+2,3,3,ink);
            }else if(id=="mill"){
                Dot(x-5,y-6,11,12,ink);Dot(x-4,y-5,9,10,wall);
                for(int k=0;k<4;k++)Dot(x-k-2,y-9+k,2*k+5,1,k==0?ink:roof);
                for(int k=-5;k<=5;k++){int w=(int)MathF.Sqrt(26-k*k);Dot(x+7-w,y+1+k,2*w+1,1,ink);if(w>2)Dot(x+8-w,y+1+k,2*w-1,1,wall);}
                Dot(x+3,y+1,9,1,ink);Dot(x+7,y-3,1,9,ink);
            }else if(country(id)){
                // An arch marks a place with a deep hall below it.
                for(int k=-7;k<=5;k++){int w=k<-3?(int)MathF.Sqrt(Math.Max(1,49-(k+3)*(k+3)*3)):7;Dot(x-w,y+k,2*w+1,1,ink);if(k>-7)Dot(x-w+1,y+k,2*w-1,1,seen?"b7a08c":wall);}
                for(int k=-3;k<=5;k++){int w=k<-1?2:3;Dot(x-w,y+k,2*w+1,1,seen?"2a1c28":ink);}
            }else{
                Dot(x-4,y-3,9,7,ink);Dot(x-3,y-4,7,9,ink);Dot(x-3,y-3,7,7,wall);Dot(x-2,y-3,4,2,seen?"fff3c6":wall);
            }
        }
        static bool country(string id)=>id is "grove" or "mines" or "undertow" or "tomb" or "glacier" or "gardens" or "keep";
        // The traveller's pin stands on the place, with its point on the road.
        var here=At(visit.ChartPlace);
        Pin(here.X,here.Y-7);
    }
}
