using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Nerath's room, under the cathedral. The floor is broken, and something grey has pushed up through it.
internal sealed partial class RiverPaint
{
    void Blend(int x,int y,int c,float amount)
    {
        // Paint half of the pixels where the tone is between two steps.
        if(((x&1)*2+(y&1)*3&3)*.25f<amount)Rect(x,y,1,1,c);
    }
    /// <summary>Noise for a whole row of whole places, a step apart: Noise(x0+i*step,y,size).</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Noise(Span<float> to,int x0,float y,float size,int step=1)
    {
        y/=size;
        int b=(int)MathF.Floor(y);
        float v=y-b;
        v*=v*(3-2*v);
        int i=0,lanes=Vector<float>.Count;
        Vector<int> high=new(unchecked(b*668265263+Salt)),low=new(unchecked((b+1)*668265263+Salt));
        Vector<float> one=Vector<float>.One,two=new(2f),three=new(3f),up=new(1-v),down=new(v);
        for(;i+lanes<=to.Length;i+=lanes){
            var x=Vector.ConvertToSingle((Counted+new Vector<int>(i))*step+new Vector<int>(x0))/new Vector<float>(size);
            var floor=Vector.Floor(x);
            var a=Vector.ConvertToInt32(floor);
            var u=x-floor;
            u*=u*(three-two*u);
            Vector<int> left=a*374761393,right=(a+Vector<int>.One)*374761393;
            var back=one-u;
            ((Weave.Dots(left+high)*back+Weave.Dots(right+high)*u)*up+(Weave.Dots(left+low)*back+Weave.Dots(right+low)*u)*down).CopyTo(to[i..]);
        }
        for(;i<to.Length;i++)to[i]=Spot(x0+i*step,b,v,size);
    }
    // One pixel of such a row.
    float Spot(int at,int b,float v,float size)
    {
        float x=at/size;
        int a=(int)MathF.Floor(x);
        float u=x-a;
        u*=u*(3-2*u);
        return (Lattice(a,b)*(1-u)+Lattice(a+1,b)*u)*(1-v)+(Lattice(a,b+1)*(1-u)+Lattice(a+1,b+1)*u)*v;
    }
    // Rect for one pixel.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void Dot(int x,int y,int c)
    {
        x+=left;y+=top;
        if((uint)x>=(uint)width || (uint)y>=(uint)height)return;
        pixels[y*width+x]=c;
        if(raised)solid[y*width+x]=true;
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    internal void LowestRoom()
    {
        const int slab=0x2f4a50;
        // Wide paving in rings around the middle, as if the room had been built for this.
        Parallel.For(T,B+4+1,[MethodImpl(MethodImplOptions.AggressiveOptimization)] (y)=>{
            Span<float> wide=stackalloc float[R-L+2],small=stackalloc float[R-L+2];
            Noise(wide,L-1,y,15);Noise(small,L+69,y*2,6);
            for(int x=L-1;x<=R;x++){
            float u=(x-240)/1.62f,v=y-140,far=MathF.Sqrt(u*u+v*v),turn=MathF.Atan2(v,u)/MathF.Tau+.5f;
            int ring=(int)(far/27);
            float along=turn*(8+ring*6)+ring*.37f,joint=MathF.Min(along%1,1-along%1)*far*MathF.Tau/(8+ring*6),edge=MathF.Min(far%27,27-far%27);
            int stone=(int)along*7349+ring*9151;
            int c=(stone&0x7fffffff)%17-8;
            float n=wide[x-L+1]*.6f+small[x-L+1]*.4f;
            if(n>.36f)c+=6;else if(n<-.4f)c-=8;
            if(joint<.9f||edge<.8f)c=-34;
            else if(far%27<2.4f)c+=v<0?-9:13;
            else if(far%27>24.4f)c+=v<0?13:-9;
            // Wet stone is darker near the walls.
            int near=Math.Min(Math.Min(x-L,R-x),y-T);
            if(near<30)c-=(30-near)/2;
            Dot(x,y,Shade(slab,c));
        }});
        // Long cracks run out from the chest to the walls.
        for(int i=0;i<17;i++){
            double a=i*Math.Tau/17+.13;
            double x=240+136*Math.Cos(a),y=140+47*Math.Sin(a);
            int n=34+Next(56);
            for(int j=0;j<n;j++){
                if(x<L+2||x>R-2||y<T+2||y>B)break;
                int w=j<n/3?2:1;
                Rect((int)x,(int)y-1,w,1,Shade(slab,-20));Rect((int)x,(int)y,w,1,0x0b1418);Rect((int)x,(int)y+1,w,1,Shade(slab,16));
                x+=Math.Cos(a)*1.3+(Next(7)-3)*.35;y+=Math.Sin(a)*.8+(Next(7)-3)*.28;
            }
        }
        // Weed and sand in the joints.
        for(int i=0;i<150;i++){
            int x=L+4+Next(R-L-8),y=T+16+Next(B-T-18),c=Next(3)==0?0x8a8a6a:Next(2)==0?0x3f6a58:0x4c7a66;
            for(int j=0;j<4;j++)Rect(x+Next(9)-4,y+Next(5)-2,2,1,c);
        }
        // The back wall is an apse of tall windows. There is only deep water-dark behind them.
        const int wall=0x24383f;
        Parallel.For(View.Top,T,[MethodImpl(MethodImplOptions.AggressiveOptimization)] (y)=>{
            Span<float> stain=stackalloc float[View.Width];
            Noise(stain,View.Left,y,13);
            for(int x=View.Left;x<View.Right;x++){
            int row=(y-View.Top)/9,shift=row%2*13,k=(x-View.Left+shift)%26;
            int c=((x-View.Left+shift)/26*31+row*17)%9-4;
            if((y-View.Top)%9==0||k==0)c-=16;else if((y-View.Top)%9==1)c+=8;
            float n=stain[x-View.Left];
            Rect(x,y,1,1,Shade(wall,c+(n>.35f?5:n<-.35f?-7:0)-Math.Max(0,(y-T+13)*2)));
        }});
        for(int i=0;i<11;i++){
            int x=-60+i*60,w=15,top=View.Top+4;
            if(Math.Abs(x-240)<8)w=19;
            for(int y=top;y<T-9;y++){
                float t=(y-top)/26f;
                int half=t<1?(int)(w*MathF.Sqrt(1-(1-t)*(1-t))*1f):w;
                Rect(x-half-3,y,half*2+7,1,0x131f25);Rect(x-half-2,y,half*2+5,1,Shade(wall,24));Rect(x-half,y,half*2+1,1,0x0a151b);
                for(int u=-half;u<=half;u++){float n=Noise(x+u+50,y*2,9);if(n>.1f)Blend(x+u,y,0x12262e,n*1.6f);}
                if(half>5){Rect(x,y,1,1,0x31484e);if((y-top)%13==0)Rect(x-half,y,half*2+1,1,0x31484e);}
            }
            // Some panes still have their old glass.
            for(int j=0;j<7;j++){int u=x-w+2+Next(w*2-6),v=top+16+Next(26);if((u-x)*(u-x)>4)Rect(u,v,4,5,new[]{0x2f6a6a,0x3a5a7a,0x6a5a3a}[Next(3)]);}
        }
        // Side walls: thick piers, and gaps where the arms have broken through.
        foreach(int d in new[]{-1,1})for(int y=T;y<View.Bottom;y++){
            for(int k=0;k<66;k++){
                int x=d<0?L-2-k:R+1+k;
                int row=y/11,c=((k+row%2*9)/18*31+row*13)%9-4;
                if(y%11==0||(k+row%2*9)%18==0)c-=16;
                int lit=d>0?8:-6;
                Rect(x,y,1,1,Shade(wall,c+lit-(k<3?-18:0)-k/5));
            }
            foreach(int hole in new[]{60,152,256}){
                float open=MathF.Sqrt(Math.Max(0,1-(y-hole)*(y-hole)/(27f*27f)));
                if(open<=0)continue;
                // The courses broke at different places, so the edge is a stair of brick ends.
                int w=(int)(open*50+9*Noise(y/11*40+hole,hole*3,17)+2*Noise(y*5,hole,5));
                if(w<=0)continue;
                for(int k=66-w;k<67;k++){
                    int x=d<0?L-2-k:R+1+k,j=k-66+w;
                    Rect(x,y,1,1,j==0?Shade(wall,34):j<4?Shade(wall,y%11==0?-40:-20-j*3):j<9?Shade(0x0f1d23,-j):0x070f14);
                }
                if(y%11==0 && Next(2)==0){int x=d<0?L-2-66+w-3:R+1+66-w-2;Rect(x,y-4,5+Next(4),4,Shade(wall,14));Rect(x,y-4,5,1,Shade(wall,34));Rect(x,y,7,1,0x0c161b);}
            }
        }
        // Benches stand in rows on both sides. All of them face down, to the floor.
        foreach(int d in new[]{-1,1})for(int i=0;i<3;i++){
            int x=240+d*(208+i%2*8),y=T+72+i*74;
            Dusk(x-20,y+3,44,7,.35);
            for(int j=0;j<5;j++){Rect(x-20,y-5+j,40,1,j==0?0x0c1417:Shade(0x4a3c34,j==1?24:4-j*7));}
            Rect(x-20,y,40,1,0x0c1417);foreach(int u in new[]{x-18,x-1,x+15})Rect(u,y+1,3,4,0x2a2220);
            // The seat has turned over, so its underside shows.
            for(int j=0;j<4;j++)Rect(x-18+Next(4),y-9+j,34-Next(5),1,Shade(0x3b302c,j*6-6));
        }
        // The lowest row of the wall is in shadow.
        for(int x=L-1;x<=R;x++)for(int y=T;y<T+17+(int)(4*Noise(x,3,13));y++)Dim(x,y,y<T+7?.5:.28);
    }
}

public partial class Room
{
    static partial void PaintThirdHall(RiverPaint paint,HallLook visit)
    {
        if(visit.Temple.Door=="undertow" && visit.Chamber.Guardian=="Nerath")paint.LowestRoom();
        if(visit.Temple.Door=="tomb" && visit.Chamber.Guardian=="Azhar")paint.NameWall();
        if(visit.Temple.Door=="glacier" && visit.Chamber.Guardian=="Ylvara")paint.LakeHall();
    }
}
