using Godot;
using System;
using System.Collections.Generic;

internal sealed partial class ThirdLandscape
{
    /// <summary>Places on this land where something small moves.</summary>
    internal sealed class Stir
    {
        internal readonly List<Vector2I> Lamps=new(),Tufts=new(),Crests=new();
        /// <summary>Lines in the ice and lit edges of crystal, one point for each pixel.</summary>
        internal readonly List<Vector2I[]> Veins=new();
        /// <summary>Torn canvas, from wind out over no wind to wind in. One pose is laid over the land at a time.</summary>
        internal readonly List<(Canvas[] Poses,Vector2I At)> Cloth=new();
        /// <summary>The hems of banners in three poses, each in its own place on the land. The rest of the cloth is baked.</summary>
        internal readonly List<(Canvas[] Poses,Rect2I Area)> Flags=new();
        /// <summary>Awnings and palm leaves. The first pose is the rest, and the steps are played after it from time to time.</summary>
        internal readonly List<(Canvas[] Poses,int[] Steps,Rect2I From,Vector2I At)> Sways=new();
        internal bool[] Road=new bool[W*H];
        internal bool On(int x,int y)=>(uint)x<W && (uint)y<H && Road[y*W+x];
    }
    internal readonly Stir Moves=new();
}

public partial class Room
{
    static float Part(float v)=>v-MathF.Floor(v);
    // A seeded number from 0 to 1. Every place has its own row of them.
    int placeSeed;
    float Lot(int n,int kind)=>(ThirdLandscape.Mixed(n,kind,404+placeSeed)&4095)/4096f;
    // A place that drifts over the whole land and comes back on the other side.
    (int X,int Y) Blown(int n,float right,float down)=>(
        (int)(Part(Lot(n,1)+right/ThirdLandscape.W)*ThirdLandscape.W)-cx,(int)(Part(Lot(n,2)+down/ThirdLandscape.H)*ThirdLandscape.H)-cy);
    static bool Near(int x,int y,int room=0)=>x>=View.Left-room && x<View.Right+room && y>=View.Top-room && y<View.Bottom+room;
    /// <summary>Snow, sand and leaves. Each land has one quiet movement, under everybody's feet.</summary>
    void LandLife(string area)
    {
        if(section is not FracturedLands {Moves:var stir} land)return;
        area=ThirdLandscape.Region(area);
        placeSeed=0;
        foreach(char c in area)placeSeed=(placeSeed*31+c)%9973;
        float time=visit.Time;
        if(area=="junction")ForestLife(stir,time);
        else if(area is "caravan" or "glassdunes" or "sunhaven" or "tomb")SandLife(stir,time);
        else if(area is "frostroad" or "whitewood" or "greyhold" or "watch" or "frostpass" or "tower" or "caverns" or "glacier")SnowLife(stir,time,area);
        foreach(var cloth in stir.Cloth){
            // Before the victory the wind of the breath fills it. Then there is no wind, and it hangs straight.
            int middle=cloth.Poses.Length/2,pose=Math.Clamp(middle+(int)MathF.Round(visit.Wind*middle),0,middle*2);
            var art=cloth.Poses[pose];
            var hung=cloth.At-new Vector2I(cx,cy);
            if(!Near(hung.X,hung.Y,120))continue;
            // Even then the torn ends lift by a pixel now and then, one strip after the other.
            int beat=pose==middle?(int)(time*4)%19:99;
            if(beat>4){frame.BlendRect(art,new(0,0,art.Width,art.Height),hung);continue;}
            const int tied=36,strip=19;
            frame.BlendRect(art,new(0,0,art.Width,tied),hung);
            for(int k=0;k*strip<art.Width;k++)
                frame.BlendRect(art,new(k*strip,tied,Math.Min(strip,art.Width-k*strip),art.Height-tied),hung+new Vector2I(k*strip,tied-(beat==k || beat==k+1?1:0)));
        }
        for(int n=0;n<stir.Flags.Count;n++){
            // A draught lifts the hem twice, and then it rests.
            int beat=(int)(time*4+n*5)%15,pose=beat<8?new[]{0,1,2,1,0,1,2,1}[beat]:0;
            var (hems,spot)=stir.Flags[n];
            var at=spot.Position-new Vector2I(cx,cy);
            if(Near(at.X,at.Y,40))frame.BlendRect(hems[pose],spot,at);
        }
        for(int n=0;n<stir.Sways.Count;n++){
            var (poses,steps,from,spot)=stir.Sways[n];
            var at=spot-new Vector2I(cx,cy);
            if(!Near(at.X,at.Y,170))continue;
            // Five steps in a second, and then two to four seconds of rest.
            float rest=2+2*Lot(n,21),whole=steps.Length*.2f+rest;
            int step=(int)(Part(time/whole+Lot(n,22))*whole*5);
            frame.BlendRect(poses[step<steps.Length?steps[step]:0],from,at);
        }
        foreach(var lamp in stir.Lamps){
            int x=lamp.X-cx,y=lamp.Y-cy,beat=(int)(time*7+lamp.X*.37f)%5;
            if(x<View.Left-4 || x>View.Right || y<View.Top-6 || y>View.Bottom)continue;
            Box(x-2,y-1,4,6,"f0923f");Box(x-2+(beat==1?1:0),y-(beat is 0 or 3?1:0),beat==2?3:4,beat==4?4:5,"ffd77c");Box(x-1+(beat==3?1:0),y+(beat==0?0:1),2,3,"fff8cd");
        }
    }
    void SnowLife(ThirdLandscape.Stir stir,float time,string area)
    {
        // Thick on the pass and at the tower, thin under the trees and in the caverns.
        int count=area switch{"frostpass"=>330,"tower"=>300,"whitewood"=>130,"caverns"=>80,"frostroad"=>200,_=>240};
        float slant=area switch{"frostpass"=>.85f,"tower"=>.62f,"watch"=>.55f,"whitewood"=>.12f,"caverns"=>.1f,_=>.28f+.2f*Lot(0,11)};
        // A low streamer of snow runs over open ground now and then.
        int lanes=area switch{"watch"=>5,"frostpass"=>4,"tower"=>3,"glacier"=>2,_=>0};
        for(int lane=0;lane<lanes;lane++){
            float turn=time/(5.6f+Lot(lane,12)*2)+lane*.27f+Lot(lane,13),part=Part(turn);
            int n=(int)turn*4+lane;
            if(part>.62f)continue;
            float along=part/.62f,strong=MathF.Sin(along*MathF.PI);
            int x=(int)(Lot(n,5)*620+along*170),y=(int)(30+Lot(n,6)*430+along*34);
            for(int k=0;k<3;k++)for(int j=0;j<84-k*17;j++){
                int a=x-j+k*9,b=y+k*4-j/5+(int)(2.6f*MathF.Sin(j*.13f+k*2+time*3));
                if(stir.On(a,b) || (j+k*3)%11>7)continue;
                frame.Tint(a-cx,b-cy,Canvas.Ink("e6f4fa"),strong*(.66f-j*.006f));
            }
        }
        Glimmer(stir,time);
        // Two sizes of flake. The large ones are near and fall faster.
        for(int n=0;n<count;n++){
            bool large=n%3==0;
            float fall=(large?31:19)+Lot(n,3)*8;
            var (x,y)=Blown(n,time*fall*slant+5*MathF.Sin(time*.9f+n),time*fall);
            // Only one flake in three crosses the road, so that warnings stay clear.
            if(!Near(x,y) || !large && stir.On(x+cx,y+cy))continue;
            Box(x,y,1,1,large?"f4fbff":"c3dae6");
            if(large){Box(x+1,y,1,1,"dcecf4");Box(x,y+1,2,1,"b4cddb");}
        }
    }
    // One point of light walks along a crack or the edge of a crystal, and then rests.
    void Glimmer(ThirdLandscape.Stir stir,float time)
    {
        for(int n=0;n<stir.Veins.Count;n++){
            var vein=stir.Veins[n];
            float part=Part(time/(4.5f+Lot(n,8)*4)+Lot(n,9))*2.6f;
            if(part>=1)continue;
            int at=(int)(part*vein.Length);
            for(int k=0;k<4 && at-k>=0;k++){
                var p=vein[at-k];
                if(Near(p.X-cx,p.Y-cy))frame.Tint(p.X-cx,p.Y-cy,Canvas.Ink("f6feff"),k==0?1:.7f-.2f*k);
            }
        }
    }
    void SandLife(ThirdLandscape.Stir stir,float time)
    {
        // A gust crosses the land from the left. In between the sand lies nearly still.
        float early=time+Lot(0,14)*7;
        float Gust(int x)=>Math.Clamp(MathF.Sin(early*.9f-x*.006f)+.45f*MathF.Sin(early*2.1f-x*.004f+1)+.12f,0,1);
        for(int n=0;n<230;n++){
            var (x,y)=Blown(n,time*(92+Lot(n,3)*50),time*7);
            float strong=Gust(x+cx);
            if(strong<=.05f || !Near(x,y,14))continue;
            bool road=stir.On(x+cx,y+cy);
            if(road && n%3!=0)continue;
            int length=6+(int)(8*Lot(n,4));
            for(int k=0;k<length;k++){
                int a=x-k,b=y+(int)(1.4f*MathF.Sin((a+cx)*.09f+n));
                frame.Tint(a,b,Canvas.Ink(road?"efc794":"e8b074"),strong*(1-.7f*k/length));
                if(n%4==0 && k<length*2/3)frame.Tint(a-2,b+1,Canvas.Ink(road?"efc794":"e8b074"),strong*.5f);
            }
        }
        // It smokes off the edge of the high ground.
        for(int n=0;n<stir.Crests.Count;n++){
            var p=stir.Crests[n];
            int x=p.X-cx,y=p.Y-cy;
            float strong=Gust(p.X);
            if(strong<.25f || !Near(x,y,24))continue;
            for(int k=0;k<9;k++){
                float part=Part(time*1.1f+k/9f+Lot(n,7));
                int a=x+(int)(part*24),b=y-1-(int)(part*5)+(int)(2*MathF.Sin(k*2.4f+n));
                int size=1+(int)(part*2.6f);
                for(int j=0;j<size;j++)for(int i=0;i<size+1;i++)frame.Tint(a+i,b+j,Canvas.Ink("efc592"),strong*.6f*(1-part));
            }
        }
    }
    void ForestLife(ThirdLandscape.Stir stir,float time)
    {
        // Grass beside the road bends in two steps when the wind goes over it.
        for(int n=0;n<stir.Tufts.Count;n++){
            var p=stir.Tufts[n];
            int x=p.X-cx,y=p.Y-cy;
            if(!Near(x,y,4))continue;
            int lean=MathF.Sin(time*1.7f-p.X*.03f-p.Y*.012f)>.25f?1:0;
            string blade=n%3==0?"8aa463":n%3==1?"6d8a51":"4c6f4e";
            Box(x,y-1,1,2,"2b4a42");Box(x+lean,y-4,1,3,blade);
            Box(x+2,y-1,1,2,"2b4a42");Box(x+2+lean,y-5,1,4,blade);
            Box(x-2,y,1,1,"2b4a42");Box(x-2+lean,y-2,1,2,blade);
        }
        for(int n=0;n<15;n++){
            // Leaves come down in slow swings and turn over at the end of each swing.
            float swing=MathF.Sin(time*1.5f+n*1.7f);
            var (x,y)=Blown(n,time*(5+n%3)+13*swing,time*(10+n%4*2)+3*MathF.Abs(swing));
            if(!Near(x,y,3))continue;
            string leaf=n%3==0?"b0ba6a":n%3==1?"86a35a":"a9966a";
            if(MathF.Abs(swing)>.75f){Box(x,y-1,1,3,leaf);Box(x+1,y,1,1,"4c6f4e");}
            else{Box(x-1,y,3,1,leaf);Box(x+(swing>0?1:-1),y-1,1,1,leaf);Box(x-1,y+1,2,1,"4c6f4e");}
        }
        for(int n=0;n<6 && stir.Tufts.Count>0;n++){
            // A pale moth goes round a tuft.
            var p=stir.Tufts[n*13%stir.Tufts.Count];
            int x=p.X-cx+(int)(17*MathF.Sin(time*(.7f+n*.06f)+n)+6*MathF.Sin(time*2.3f+n)),y=p.Y-cy-13+(int)(7*MathF.Sin(time*1.3f+n*2));
            if(!Near(x,y,3))continue;
            bool open=(int)(time*9+n)%2==0;
            Box(x,y,1,2,"8d9478");
            if(open){Box(x-2,y-1,2,2,"dfe4cd");Box(x+1,y-1,2,2,"f1f3e2");}else{Box(x-1,y-2,1,2,"dfe4cd");Box(x+1,y-2,1,2,"f1f3e2");}
        }
    }
}
