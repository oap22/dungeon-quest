using Godot;
using System;
using System.Threading.Tasks;
using V=System.Numerics.Vector2;

// More materials for the warnings on the ground. These work on ground of any shape, because they ask only
// how deep a pixel lies and how far along the blow it is. See Omen for the signal that they share.
public partial class Room
{
    /// <summary>Ground of any shape in a hall. The walls of the hall cut it off.</summary>
    /// <param name="like">The simple mark that lies in the same way. If the ground is larger than its box, say that it needs the whole hall.</param>
    OmenGround Ground(object key,Omen like,Func<V,bool> holds,Func<V,float> along=null,bool whole=false,int roof=Arena.Top)=>Study(key,()=>{
        var (left,top,right,bottom)=whole?(Arena.Left,roof,Arena.Right,Arena.Bottom):like.Box;
        return new(key,like,(Math.Max(left,Arena.Left),Math.Max(top,roof),Math.Min(right,Arena.Right),Math.Min(bottom,Arena.Bottom)),holds,along);
    });
    /// <summary>All places closer to a line than this: a lane with two round ends.</summary>
    OmenGround Lane(V from,V to,float half,int roof=Arena.Top)
    {
        float length=V.Distance(from,to);
        var way=length<.01f?V.UnitX:(to-from)/length;
        return Ground(("lane",from,to,half),Omen.Line(from-way*half,way,length+2*half,half),p=>V.Distance(p,from+way*Math.Clamp(V.Dot(p-from,way),0,length))<half,roof:roof);
    }
    /// <summary>The colour of one pixel of the ground, and how strongly it covers the floor.</summary>
    delegate (Color Ink,float Strength) OmenTone(int x,int y,int i);
    /// <summary>Below 1 the material lets through what is under it. The rim never does.</summary>
    float omenThin=1;
    /// <summary>Give every pixel inside the ground its tone, once.</summary>
    void OmenPaint(OmenGround on,OmenTone tone)
    {
        int left=Math.Max(on.Left,cx+View.Left),right=Math.Min(on.Left+on.Wide-1,cx+View.Right);
        int top=Math.Max(on.Top,cy+View.Top),bottom=Math.Min(on.Top+on.High-1,cy+View.Bottom);
        if(bottom<top)return;
        Parallel.For(top,bottom+1,y=>{
            for(int x=left;x<=right;x++){
                int i=(y-on.Top)*on.Wide+x-on.Left;
                if(on.Depth[i]<=0)continue;
                var (ink,strength)=tone(x,y,i);
                if(strength>0)frame.Tint(x-cx,y-cy,ink,strength*omenThin);
            }
        });
    }
    // Broken ground: the plane cut into cells of any form. One tile of it is worked out once and laid side by side.
    const int CellTile=256;
    sealed record Cells(float[] Gap,byte[] Id);
    static readonly System.Collections.Generic.Dictionary<int,Cells> cellTiles=new();
    /// <param name="size">How large a cell is. It must divide 256.</param>
    static Cells Broken(int size)
    {
        if(cellTiles.TryGetValue(size,out var known))return known;
        var gap=new float[CellTile*CellTile];var ids=new byte[gap.Length];
        int count=CellTile/size;
        for(int y=0;y<CellTile;y++)for(int x=0;x<CellTile;x++){
            float first=1e9f,second=1e9f;int mine=0;
            for(int b=y/size-1;b<=y/size+1;b++)for(int a=x/size-1;a<=x/size+1;a++){
                int id=(b+count)%count*count+(a+count)%count;
                float u=(a+Grain(id,size))*size-x,v=(b+Grain(id,size+1))*size-y,far=MathF.Sqrt(u*u+v*v);
                if(far<first){second=first;first=far;mine=id;}else if(far<second)second=far;
            }
            gap[y*CellTile+x]=(second-first)/2;ids[y*CellTile+x]=(byte)(Grain(mine,size+2)*255);
        }
        return cellTiles[size]=new(gap,ids);
    }
    static int Tile(int x,int y)=>(y&CellTile-1)*CellTile+(x&CellTile-1);
    /// <summary>A slow wave over the floor, from -1 to 1.</summary>
    static float Swell(float x,float y)=>(MathF.Sin(x+1.7f*MathF.Sin(y*.7f))+MathF.Sin(y*1.3f-x*.4f+1.1f*MathF.Sin(x*.6f)))/2;

    void OmenFill(OmenGround on,Matter matter,float ready)
    {
        switch(matter){
            case Matter.Gouge:GougeFill(on,ready);break;
            case Matter.Stone:StoneFill(on,ready);break;
            case Matter.Night:NightFill(on,ready,false);break;
            case Matter.Stars:NightFill(on,ready,true);break;
            case Matter.Rime:RimeFill(on,ready);break;
            case Matter.Glyphs:GlyphFill(on,ready);break;
            case Matter.Ice:IceFill(on,ready);break;
            case Matter.Wax:WaxFill(on,ready);break;
            case Matter.Paper:PaperFill(on,ready);break;
            case Matter.Iron:IronFill(on,ready);break;
            case Matter.Sea:SeaFill(on,ready);break;
            case Matter.Thorns:ThornFill(on,ready);break;
            case Matter.Steel:BladeFill(on,ready,"10161f","f4fbff","8fa6b8");break;
            case Matter.Gold:BladeFill(on,ready,"1c1006","fff0b4","c08a34");break;
            case Matter.Glass:GlassFill(on,ready);break;
            case Matter.Sand:SandFill(on,ready);break;
            case Matter.Gnaw:GnawFill(on,ready);break;
            case Matter.Mud:MudFill(on,ready);break;
            case Matter.Earth:EarthFill(on,ready);break;
            case Matter.Straw:StrawFill(on,ready);break;
            case Matter.Shadow:ShadowFill(on,ready);break;
        }
    }

    // Aldren and the clawed ones: fingers dig into the floor and pull. The stone tears open behind them.
    void GougeFill(OmenGround on,float ready,bool feint=false,int fingers=0)
    {
        Color dust=Canvas.Ink("0c0a10"),hole=Canvas.Ink("050408"),lip=Canvas.Ink(feint?"8e96a8":"c4bcae"),stone=Canvas.Ink("6a6470");
        bool arc=on.Mark.Shape is not (Omen.Form.Line or Omen.Form.Band);
        float whole=arc?on.Mark.Far-on.Mark.Near:on.Mark.Wide*2,start=arc?on.Mark.Near:-on.Mark.Wide;
        // On wide ground the whole hand is dragged along more than once.
        if(fingers==0)fingers=whole>80?(int)(whole/15):Math.Clamp((int)(whole/10),3,5);
        float space=whole/fingers,thick=(feint?.18f:.27f)*Math.Min(space,13)/space;
        float[] cross=on.Cross,go=arc?on.Sweep:on.Along;
        float length=arc?1:Math.Max(1,on.Mark.Far);
        OmenPaint(on,(x,y,i)=>{
            float t=go[i],s=(cross[i]-start)/space;
            int f=Math.Clamp((int)MathF.Floor(s),0,fingers-1);
            // The middle fingers are longer, and no finger goes quite straight.
            float tip=ready*1.06f-MathF.Abs(f-(fingers-1)/2f)*.03f-Grain(f,41)*.03f,back=tip-t;
            float off=(s-f-.5f+Math.Min(.09f,1.5f/space)*MathF.Sin(t*length*.06f+f*2.1f))*space;
            float half=space*thick*Math.Clamp(back*(arc?7:length/22),0,1)*(.8f+.2f*MathF.Sin(t*length*.21f+f));
            if(back>0 && half>.4f){
                if(MathF.Abs(off)<half)return (hole,feint?.55f:.9f);
                if(off>0 && off<half+1.3f)return (lip,feint?.45f:.8f);
                if(off<0 && off>-half-1)return (stone,.5f);
            }
            return (dust,t<tip?.34f:.14f);
        });
        if(feint)return;
        // Chips jump out at the finger tips and stay beside the furrows.
        foreach(var (at,i,id) in on.Loose(9)){
            float age=ready-go[i];
            if(age<0 || Grain(id,3)<.45f)continue;
            float up=age<.12f?age/.12f*(1-age/.12f)*22:0;
            OmenDot(at+new V(0,1),"050408",.7f);OmenDot(at-new V(0,up),"d6cfc2");OmenDot(at+new V(1,-up),"857d86");
        }
    }
    // A heavy blow: the floor cracks open before it.
    void StoneFill(OmenGround on,float ready)
    {
        var large=Broken(32);var small=Broken(16);
        Color dark=Canvas.Ink("0b0a10"),gap=Canvas.Ink("030205"),lit=Canvas.Ink("b9b2a8");
        OmenPaint(on,(x,y,i)=>{
            float come=Math.Clamp((ready*1.15f-on.Along[i])*4,0,1);
            if(come<=0)return (dark,.14f);
            int at=Tile(x,y);
            float wide=.5f+1.5f*come;
            if(large.Gap[at]<wide)return (gap,.92f);
            if(large.Gap[Tile(x,y-1)]<wide || large.Gap[Tile(x-1,y)]<wide)return (lit,.62f*come);
            if(come>.6f && small.Gap[at]<.6f)return (gap,.7f);
            // Some plates sink a little.
            return (dark,.22f+.3f*come*(large.Id[at]/255f));
        });
        foreach(var (at,i,id) in on.Loose(12)){
            float age=ready*1.15f-on.Along[i];
            if(age<0 || Grain(id,3)<.5f)continue;
            // Grit shakes on the plates.
            float up=2+2*MathF.Sin(clock*17+id);
            OmenDot(at+new V(0,1),"030205",.6f);OmenDot(at-new V(0,up*ready),"d8d0c2");
        }
    }
    // The sky under the floor. For Varkun the stars go out one after the other. For the others they light up and join.
    void NightFill(OmenGround on,float ready,bool light)
    {
        Color deep=Canvas.Ink("05040f"),rim=Canvas.Ink("7a6ae0"),haze=Canvas.Ink("2c1f5e");
        OmenPaint(on,(x,y,i)=>{
            float past=ready*1.05f-on.Along[i]+.025f*Swell(x*.13f,y*.13f);
            if(past<0)return (deep,.42f);
            if(!light)return past<.02f?(rim,.7f):(deep,past<.05f?.78f:.93f);
            float cloud=Swell(x*.045f+clock*.1f,y*.06f);
            return cloud>.25f?(haze,.8f):(deep,.84f);
        });
        var lit=new System.Collections.Generic.List<V>();
        foreach(var (at,i,id) in on.Loose(15,3)){
            float past=ready*1.05f-on.Along[i];
            bool on_=light?past>=0:past<0;
            if(!on_){
                // A star that has just gone out leaves a short trail.
                if(!light && past<.1f)for(int k=0;k<5;k++)OmenIn(on,at+on.Mark.Way*k,"b8a8ff",(1-past*10)*(1-k/5f));
                continue;
            }
            if(light){
                // Two of three stars join the nearest one that is there already.
                V near=default;float far=30;
                foreach(var one in lit)if(V.Distance(one,at)<far){near=one;far=V.Distance(one,at);}
                if(far<30 && Grain(id,12)<.67f)for(float k=4;k<far-3;k++)OmenIn(on,V.Lerp(near,at,k/far),"8f86e8",.75f);
                lit.Add(at);
            }
            bool big=Grain(id,4)>.55f;
            float beam=light?Math.Clamp(past*6,0,1):1;
            OmenIn(on,at,"ffffff",beam);
            if(!big)continue;
            for(int k=1;k<=2;k++)foreach(var way in new[]{V.UnitX,-V.UnitX,V.UnitY,-V.UnitY})OmenIn(on,at+way*k,k==1?"d8d0ff":"8f86e8",beam);
        }
    }
    // Frost that covers the floor in plates, for ground of any shape.
    void RimeFill(OmenGround on,float ready)
    {
        var plates=Broken(32);var fine=Broken(16);
        Color cold=Canvas.Ink("0a1c34"),blue=Canvas.Ink("5f9cc8"),pale=Canvas.Ink("a8d8f0"),white=Canvas.Ink("f4fdff"),deep=Canvas.Ink("1b456c");
        float length=Math.Max(24,on.Mark.Far-on.Mark.Near);
        OmenPaint(on,(x,y,i)=>{
            int at=Tile(x,y);
            float past=ready*1.1f-on.Along[i]-plates.Id[at]/255f*.08f;
            if(past<0)return (cold,.16f);
            float edge=plates.Gap[at];
            if(past*length<2)return (white,.8f);
            if(edge<.8f)return (white,.85f);
            if(edge<2)return (deep,.75f);
            if(fine.Gap[at]<.6f && edge<9)return (pale,.6f);
            return plates.Id[at]>150?(blue,.34f):(cold,.42f);
        });
        // Six pointed crystals stand on the plates.
        foreach(var (at,i,id) in on.Loose(26,6)){
            float past=ready*1.1f-on.Along[i]-.1f;
            if(past<0)continue;
            float size=Math.Min(1,past*7)*(4+Grain(id,5)*3);
            for(int k=0;k<6;k++){
                float a=k*MathF.PI/3+Grain(id,6);
                var way=new V(MathF.Cos(a),MathF.Sin(a));
                for(float r=1;r<=size;r+=.8f){OmenIn(on,at+way*r+new V(0,1),"12304c",.7f);OmenIn(on,at+way*r,"e8f9ff");}
                foreach(int d in new[]{-1,1})for(float r=1;r<2.6f && size>4;r+=.8f)OmenIn(on,at+way*(size*.55f)+new V(MathF.Cos(a+d*.9f),MathF.Sin(a+d*.9f))*r,"bfe8fb");
            }
        }
    }
    // Azhar and his dead: names in the floor. They light up in the order in which he reads them.
    static readonly string[] signs={
        "#####.#...#.#.#.#...#.#####", // a house
        ".###.#...#.#.#..###...#..", // an eye that weeps
        "..#...###.#.#.#..#....#..", // a man with raised arms
        "#...##...##.#.##.#.#.#.#.", // a reed
        ".###.#.#.#.###...#..#####", // a key of life
        "#.#.#.###..#.#..###.#.#.#", // the sun
        "####..#...###..#.....####", // a snake
        "..#...#.#.#...#.#.#.#...#"  // a hill with a door
    };
    void GlyphFill(OmenGround on,float ready)
    {
        Color floor=Canvas.Ink("120a08"),cut=Canvas.Ink("2e1a10"),gold=Canvas.Ink("ffcf6a"),edge=Canvas.Ink("7a4a1c"),line=Canvas.Ink("5a3816");
        const int wide=13,high=15;
        OmenPaint(on,(x,y,i)=>{
            int a=(int)MathF.Floor(x/(float)wide),b=(int)MathF.Floor(y/(float)high),u=x-a*wide,v=y-b*high;
            float past=ready*1.05f-on.Along[i];
            float shade=past>0?.6f:.24f;
            if(v==0)return (line,past>0?.7f:.35f);
            // A sign is read as a whole, or not at all.
            int mx=a*wide+6-on.Left,my=b*high+8-on.Top;
            if(mx<0 || my<0 || mx>=on.Wide || my>=on.High || on.Depth[my*on.Wide+mx]<8)return (floor,shade);
            float mine=ready*1.05f-on.Along[my*on.Wide+mx];
            int s=(u-1)>>1,t=(v-3)>>1;
            var sign=signs[(int)(Grain(a*17+b*301,7)*7.99f)];
            bool Holds(int p,int q)=>p>=0 && q>=0 && p<5 && q<5 && u>0 && v>2 && sign[q*5+p]=='#';
            if(Holds(s,t))return mine>0?(gold,mine<.08f?1:.86f):(cut,.75f);
            if(mine>0 && (Holds((u-2)>>1,(v-4)>>1) || Holds(s,(v-4)>>1)))return (edge,.85f);
            return (floor,shade);
        });
    }
    // Ylvara: the ice over the deep lake breaks, and black water stands in the cracks.
    void IceFill(OmenGround on,float ready)
    {
        var plates=Broken(32);
        Color water=Canvas.Ink("02080f"),edge=Canvas.Ink("ffffff"),side=Canvas.Ink("6fb2d6"),plate=Canvas.Ink("bfe4f6"),dim=Canvas.Ink("0c2a44");
        OmenPaint(on,(x,y,i)=>{
            float come=Math.Clamp((ready*1.12f-on.Along[i])*2.6f,0,1);
            if(come<=0)return (dim,.16f);
            float wide=.5f+3.6f*come,gap=plates.Gap[Tile(x,y)];
            if(gap<wide)return (water,.93f);
            // Each plate has a bright upper edge and shows its blue side below.
            if(plates.Gap[Tile(x,y-2)]<wide || gap<wide+.8f)return (edge,.9f);
            if(plates.Gap[Tile(x,y+2)]<wide)return (side,.8f);
            return plates.Id[Tile(x,y)]>120?(plate,.3f):(dim,.36f);
        });
    }
    // Caelan: wax runs in from the rim and covers the floor. It also shows when the candles are out.
    void WaxFill(OmenGround on,float ready)
    {
        Color dark=Canvas.Ink("140a08"),wax=Canvas.Ink("d8c49a"),light=Canvas.Ink("fff4d2"),low=Canvas.Ink("9a7c52");
        float deepest=0;
        foreach(float d in on.Depth)deepest=Math.Max(deepest,d);
        float Front(int x,int y)=>2+(deepest+6)*ready*ready*.4f+ready*Math.Min(deepest,30)*(.42f+.34f*Swell(x*.17f,y*.17f));
        OmenPaint(on,(x,y,i)=>{
            float d=on.Depth[i];
            if(d<2.6f)return (dark,.5f);
            float over=Front(x,y)-d;
            if(over<-2)return (dark,.4f);
            if(over<0)return (dark,.75f);
            if(over<1.4f)return (light,.95f);
            if(over<3)return (wax,.9f);
            // It has cooled in rings behind the front.
            return over%7<1?(low,.7f):(wax,.62f);
        });
        // Drops that ran ahead.
        foreach(var (at,i,id) in on.Loose(17,6)){
            if(on.Depth[i]<Front((int)at.X,(int)at.Y)+4 || Grain(id,8)>ready*1.3f)continue;
            int size=Grain(id,9)>.5f?2:1;
            for(int v=-size;v<=size;v++)for(int u=-size;u<=size;u++)if(u*u+v*v<=size*size+1)OmenIn(on,at+new V(u,v),u+v<0?"fff4d2":"c8ae80");
        }
    }
    // Auren and everything that is written: a page that burns along the way of the blow.
    void PaperFill(OmenGround on,float ready)
    {
        Color page=Canvas.Ink("d8c49c"),word=Canvas.Ink("3c2a20"),brown=Canvas.Ink("5a3418"),flame=Canvas.Ink("fff2a8"),hot=Canvas.Ink("ff8a30"),coal=Canvas.Ink("0a0607"),ash=Canvas.Ink("4a4248");
        var cracks=Broken(16);
        float length=Math.Max(24,on.Mark.Far-on.Mark.Near);
        OmenPaint(on,(x,y,i)=>{
            float past=(ready*1.04f-on.Along[i])*length+3*Swell(x*.2f,y*.2f)+1.5f*Swell(x*.5f,y*.5f);
            if(past<0){
                if(past>-4)return (brown,.7f);
                // Lines of a letter that nobody can read any more.
                int row=y-(int)MathF.Floor(y/7f)*7,word_=(int)MathF.Floor(x/3f);
                bool ink=row is 2 or 3 && Grain(word_,(y-row)/7)>.3f && (row==2 || Grain(word_,(y-row)/7+50)>.4f);
                return ink?(word,.62f):(page,.3f);
            }
            if(past<1.6f)return (flame,1);
            if(past<4)return (hot,.95f);
            float gap=cracks.Gap[Tile(x,y)];
            if(gap<.7f)return (past<22?hot:ash,past<22?.9f*(1-past/26):.55f);
            return (coal,.74f);
        });
        foreach(var (at,i,id) in on.Loose(13)){
            float past=ready*1.04f-on.Along[i],life=(clock*.8f+Grain(id,3))%1;
            if(past<.02f || Grain(id,4)<.5f)continue;
            // Sparks rise from the burnt page.
            OmenIn(on,at+new V(3*MathF.Sin(life*6+id),-life*12),life<.5f?"ffd27a":"d8622c",1-life);
        }
    }
    // The Iron Colossus: the plates of the floor grow hot.
    void IronFill(OmenGround on,float ready)
    {
        Color seam=Canvas.Ink("060304"),iron=Canvas.Ink("2a1a1a"),red=Canvas.Ink("a82a14"),orange=Canvas.Ink("ff8428"),white=Canvas.Ink("ffe9a8");
        const int wide=26,high=16;
        OmenPaint(on,(x,y,i)=>{
            int b=(int)MathF.Floor(y/(float)high),shift=(b&1)*wide/2,a=(int)MathF.Floor((x+shift)/(float)wide),u=x+shift-a*wide,v=y-b*high;
            if(u==0 || v==0 || on.Depth[i]<2)return (seam,.9f);
            float heat=Math.Clamp((ready*1.25f-on.Along[i])*1.7f+Grain(a,b)*.16f-.08f,0,1);
            var ink=heat<.35f?iron.Lerp(red,heat/.35f):heat<.75f?red.Lerp(orange,(heat-.35f)/.4f):orange.Lerp(white,(heat-.75f)*2);
            // Light from above on each plate, and a bolt in each corner.
            bool bolt=u is 3 or wide-3 && v is 3 or high-3;
            return bolt?(seam,.8f):u==1 || v==1?(ink.Lightened(.28f),.9f):(ink,.5f+.36f*heat);
        });
    }
    // The coast: the sea comes in over the floor with foam at its front.
    void SeaFill(OmenGround on,float ready)
    {
        Color wet=Canvas.Ink("03141c"),water=Canvas.Ink("0a3e4c"),deep=Canvas.Ink("05222e"),wave=Canvas.Ink("3f9aa6"),foam=Canvas.Ink("eefcf6"),thin=Canvas.Ink("9fd8d4");
        float length=Math.Max(24,on.Mark.Far-on.Mark.Near);
        OmenPaint(on,(x,y,i)=>{
            float past=(ready*1.06f-on.Along[i])*length+4*Swell(x*.13f+clock,y*.13f);
            if(past<0)return (wet,.2f);
            if(past<2.4f)return (foam,.95f);
            float swell=Swell(x*.1f+clock*.8f,y*.24f-clock*.5f);
            if(past<10 && (int)(past+5*swell)%5==0)return (thin,.8f);
            if(MathF.Abs(swell-.15f)<.05f)return (wave,.9f);
            return swell>.5f?(water,.88f):(deep,.84f);
        });
    }
    // Rosethorn and the Weald: briars run over the floor, and roses open on them.
    void ThornFill(OmenGround on,float ready)
    {
        Color dark=Canvas.Ink("0b0f0c"),stem=Canvas.Ink("4f7a34"),light=Canvas.Ink("a8c86a"),under=Canvas.Ink("0a1408"),thorn=Canvas.Ink("e8dcb0");
        static float Vine(float x,float y)=>MathF.Sin(x*.085f+1.9f*MathF.Sin(y*.047f+.6f))+MathF.Sin(y*.095f+1.6f*MathF.Sin(x*.052f));
        OmenPaint(on,(x,y,i)=>{
            float past=ready*1.1f-on.Along[i];
            if(past<0)return (dark,.16f);
            // The way over the slope of the field gives every stem the same thickness.
            float f=Vine(x,y),gx=Vine(x+1,y)-f,gy=Vine(x,y+1)-f,off=f/MathF.Max(.02f,MathF.Sqrt(gx*gx+gy*gy)),half=2.1f*Math.Min(1,past*9);
            if(MathF.Abs(off)<half)return off<-.4f?(light,1):(stem,1);
            float beat=(x+y*2)%13;
            if(beat<0)beat+=13;
            if(past>.1f && MathF.Abs(off)<half+4-beat*2 && beat<2)return (thorn,.95f);
            if(off>0 && off<half+2)return (under,.8f);
            return (dark,.42f);
        });
        foreach(var (at,i,id) in on.Loose(34,6)){
            float open=Math.Clamp((ready*1.1f-on.Along[i]-.16f)*5,0,1);
            if(open<=0)continue;
            float size=1.5f+4*open;
            for(int v=-6;v<=6;v++)for(int u=-6;u<=6;u++){
                float r=MathF.Sqrt(u*u+v*v*1.3f),a=MathF.Atan2(v,u);
                if(r>size*(.82f+.18f*MathF.Cos(a*5)))continue;
                OmenIn(on,at+new V(u,v),r>size-1.2f?"5a0f1c":MathF.Sin(a*2+r*1.5f)>.2f?"e84a58":"a81e34");
            }
        }
    }
    // Swords and scythes: the cuts are already there, thin and bright, before the blade is.
    void BladeFill(OmenGround on,float ready,string dark,string bright,string dull)
    {
        Color floor=Canvas.Ink(dark),white=Canvas.Ink(bright),grey=Canvas.Ink(dull),shade=Canvas.Ink("040406");
        bool arc=on.Mark.Shape is not (Omen.Form.Line or Omen.Form.Band);
        float whole=arc?on.Mark.Far-on.Mark.Near:on.Mark.Wide*2,start=arc?on.Mark.Near:-on.Mark.Wide;
        float[] cross=on.Cross,go=on.Sweep;
        float space=Math.Clamp(whole/6,5,9);
        OmenPaint(on,(x,y,i)=>{
            float s=(cross[i]-start)/space,t=go[i],past=ready*1.05f-t;
            int k=(int)MathF.Floor(s);
            if(past<0)return (floor,.18f);
            float off=(s-k)*space-space/2,from=Grain(k,21)*.22f,to=1-Grain(k,22)*.2f;
            if(t>from && t<to){
                // Long and thin at both ends. Every third cut is a deep one.
                float half=(k%3==1?1.7f:.8f)*MathF.Sqrt(Math.Clamp(MathF.Min(t-from,to-t)*6,0,1));
                if(MathF.Abs(off)<half)return past<.2f?(white,1):(k%3==1?white:grey,.9f);
                if(off>0 && off<half+1.4f)return (shade,.85f);
            }
            return (floor,.46f);
        });
    }
    // The Perfect Knight: the floor becomes a mirror, and the mirror is broken.
    void GlassFill(OmenGround on,float ready)
    {
        var shards=Broken(32);
        Color dark=Canvas.Ink("0c1a2a"),crack=Canvas.Ink("ffffff"),under=Canvas.Ink("040a12"),sky=Canvas.Ink("9cc6de"),low=Canvas.Ink("38607c"),deep=Canvas.Ink("162f44");
        OmenPaint(on,(x,y,i)=>{
            int at=Tile(x,y);
            float past=ready*1.1f-on.Along[i]-shards.Id[at]/255f*.1f,gap=shards.Gap[at];
            if(past<0)return (dark,.18f);
            if(gap<.8f)return (crack,.95f);
            if(gap<2)return (under,.8f);
            // Each piece holds another part of the light.
            int id=shards.Id[at],glint=(x+y+id*3)%23;
            if(glint<2)return (sky,.85f);
            return id>170?(sky,.42f):id>85?(low,.55f):(deep,.72f);
        });
    }
    // The desert: the sand runs in waves toward the blow and sinks.
    void SandFill(OmenGround on,float ready)
    {
        Color dark=Canvas.Ink("2a160c"),low=Canvas.Ink("5c3a1c"),sand=Canvas.Ink("c4935a"),light=Canvas.Ink("ffe2a6");
        float length=Math.Max(24,on.Mark.Far-on.Mark.Near);
        OmenPaint(on,(x,y,i)=>{
            float past=ready*1.08f-on.Along[i];
            if(past<0)return (dark,.2f);
            float wave=on.Along[i]*length+3.4f*Swell(x*.09f,y*.09f)-clock*9;
            wave-=MathF.Floor(wave/8)*8;
            if(on.Depth[i]<2)return (dark,.7f);
            if(past*length<2.5f)return (light,.85f);
            return wave<1.1f?(light,.92f):wave<3.4f?(sand,.72f):wave<5?(low,.7f):(dark,.66f);
        });
        foreach(var (at,i,id) in on.Loose(11)){
            float past=ready*1.08f-on.Along[i],hop=(clock*1.7f+Grain(id,3))%1;
            if(past>0 && Grain(id,4)>.4f)OmenIn(on,at-new V(0,hop*(1-hop)*22),"ffe2a6",.9f);
        }
    }
    // The Rat King: they gnaw the floor away from the rim, and they look up out of the hole.
    void GnawFill(OmenGround on,float ready)
    {
        var bites=Broken(16);
        Color dark=Canvas.Ink("0c0709"),hole=Canvas.Ink("020102"),wood=Canvas.Ink("a8825a"),splinter=Canvas.Ink("ecd2a0");
        float deepest=0;
        foreach(float d in on.Depth)deepest=Math.Max(deepest,d);
        float Left(int x,int y,float d)=>d-(deepest+8)*(ready+ready*ready)/2-(4.5f-Math.Min(4.5f,bites.Gap[Tile(x,y)]))*1.5f;
        OmenPaint(on,(x,y,i)=>{
            float left=Left(x,y,on.Depth[i]);
            if(left<0)return (hole,.93f);
            if(left<1.2f)return (splinter,.9f);
            return left<3?(wood,.8f):(dark,.32f);
        });
        foreach(var (at,i,id) in on.Loose(21,6)){
            if(Left((int)at.X,(int)at.Y,on.Depth[i])>-5)continue;
            foreach(int d in new[]{-2,2}){OmenIn(on,at+new V(d,0),"ff5a4a");OmenIn(on,at+new V(d+1,0),"a81e22");OmenIn(on,at+new V(d,-1),"5a1014");}
        }
    }
    // Mudbell and the marsh: mud rises through the floor and bubbles.
    void MudFill(OmenGround on,float ready)
    {
        Color wet=Canvas.Ink("120e08"),mud=Canvas.Ink("3a2c18"),deep=Canvas.Ink("22180d"),shine=Canvas.Ink("a89058"),edge=Canvas.Ink("6a5228");
        OmenPaint(on,(x,y,i)=>{
            float past=ready*1.06f-on.Along[i]+.05f*Swell(x*.15f,y*.15f);
            if(past<0)return (wet,.2f);
            if(past<.05f)return (edge,.9f);
            float swell=Swell(x*.08f+clock*.3f,y*.16f);
            return MathF.Abs(swell-.45f)<.05f?(shine,.75f):swell>.1f?(mud,.88f):(deep,.86f);
        });
        foreach(var (at,i,id) in on.Loose(18,4)){
            if(ready*1.06f-on.Along[i]<.06f)continue;
            float life=(clock*.7f+Grain(id,3))%1,size=1+4*life;
            for(float a=0;a<MathF.Tau;a+=.35f)OmenIn(on,at+new V(MathF.Cos(a)*size,MathF.Sin(a)*size*.75f),a is >3.3f and <5.4f?"e8d08a":"7a6034",life>.85f?.5f:1);
        }
    }
    // Things that come up from below: the ground lifts in clods. Under a plough it lies in furrows.
    void EarthFill(OmenGround on,float ready)
    {
        Color dark=Canvas.Ink("120a08"),gap=Canvas.Ink("060303"),clod=Canvas.Ink("5c3c24"),low=Canvas.Ink("3a2416"),light=Canvas.Ink("b48a56");
        if(on.Mark.Shape==Omen.Form.Line){
            var cross=on.Cross;
            float space=on.Mark.Wide*2/Math.Max(3,MathF.Round(on.Mark.Wide*2/9));
            OmenPaint(on,(x,y,i)=>{
                float past=ready*1.05f-on.Along[i];
                if(past<0)return (dark,.18f);
                float s=cross[i]+on.Mark.Wide+1.2f*MathF.Sin(on.Along[i]*on.Mark.Far*.09f);
                s-=MathF.Floor(s/space)*space;
                float lump=Grain((int)(on.Along[i]*on.Mark.Far/4),(int)((cross[i]+200)/space))*1.6f;
                return s<2.4f?(gap,.92f):s<3.6f+lump*.5f?(light,.95f):s<space-2+lump*.6f?(clod,.88f):(low,.88f);
            });
            return;
        }
        var clods=Broken(16);
        OmenPaint(on,(x,y,i)=>{
            int at=Tile(x,y);
            float come=Math.Clamp((ready*1.12f-on.Along[i]-clods.Id[at]/255f*.08f)*4,0,1);
            if(come<=0)return (dark,.18f);
            float wide=.5f+1.6f*come,edge=clods.Gap[at];
            if(edge<wide)return (gap,.92f);
            if(clods.Gap[Tile(x,y-2)]<wide)return (light,.9f*come);
            return clods.Id[at]>128?(clod,.8f*come):(low,.8f*come);
        });
    }
    // The Corn Dolls: straw is laid out on the floor, stalk by stalk.
    void StrawFill(OmenGround on,float ready)
    {
        OmenShade(on,"1c1008",.18f,.46f,ready,i=>on.Along[i]);
        foreach(var (at,i,id) in on.Loose(6)){
            if(ready*1.1f<Grain(id,3)*.9f)continue;
            // Woven like a mat: over and under.
            float a=(id&1)==0?.5f:2.4f;
            a+=Grain(id,4)*.5f;
            var way=new V(MathF.Cos(a),MathF.Sin(a)*.8f);
            for(int k=-5;k<=5;k++){OmenIn(on,at+way*k+new V(0,1),"2a180a",.75f);OmenIn(on,at+way*k,k<-2?"ffe9a8":(id&2)==0?"d8a850":"b4802e");}
        }
    }
    // A shadow that is longer than the one who throws it.
    void ShadowFill(OmenGround on,float ready)
    {
        Color dark=Canvas.Ink("030206"),edge=Canvas.Ink("6c6488"),dim=Canvas.Ink("0a0812"),smoke=Canvas.Ink("201a34");
        float length=Math.Max(24,on.Mark.Far-on.Mark.Near);
        var cross=on.Cross;
        OmenPaint(on,(x,y,i)=>{
            // Its front has long fingers.
            float reach=7*MathF.Abs(MathF.Sin(cross[i]*.28f))+3*Swell(x*.1f+clock*.6f,y*.1f);
            float past=(ready*1.12f-on.Along[i])*length-reach;
            if(past<0)return (dim,.2f);
            if(past<1.3f)return (edge,.85f);
            float drift=Swell(x*.07f-clock*.4f,y*.13f+clock*.2f);
            return drift>.42f?(smoke,.82f):(dark,.86f);
        });
    }
}
