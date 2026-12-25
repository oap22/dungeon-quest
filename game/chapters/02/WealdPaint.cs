using System;

// The rockslide that shuts the north road. Painted once with the ground.
internal sealed partial class RiverPaint
{
    /// <summary>
    /// A squared block that has fallen and lies turned. Half and deep are its sides, tall its height, turn its angle.
    /// Tilt lifts the left end (below zero) or the right one.
    /// </summary>
    void Block(int x,int y,int half,int deep,int tall,double turn,int tilt,int c)
    {
        // One corner has broken away. The view looks down at a slant, so depth is shorter than width.
        double[] us={-half,half,half,half*.55,-half},vs={-deep,-deep,deep*.35,deep,deep};
        int n=us.Length;var gx=new double[n];var gy=new double[n];var ty=new double[n];
        double co=Math.Cos(turn),si=Math.Sin(turn),low=0;
        for(int i=0;i<n;i++){
            gx[i]=us[i]*co-vs[i]*si;gy[i]=(us[i]*si+vs[i]*co)*.58;low=Math.Max(low,gy[i]);
        }
        for(int i=0;i<n;i++){gx[i]+=x;gy[i]+=y-low;ty[i]=gy[i]-tall-tilt*(gx[i]-x)/half;}
        int line=Shade(c,-86),from=(int)Math.Floor(System.Linq.Enumerable.Min(gx)),to=(int)Math.Ceiling(System.Linq.Enumerable.Max(gx));
        // The top and the foot of every column. North is the back edge of the top, south its front edge.
        var north=new int[to-from+1];var south=new int[to-from+1];var foot=new int[to-from+1];var tone=new int[to-from+1];var seam=new bool[to-from+1];
        for(int q=from;q<=to;q++){
            double back=1e9,front=-1e9,ground=-1e9;int look=0,at=-1;
            for(int i=0;i<n;i++){
                int j=(i+1)%n;double u=Math.Min(gx[i],gx[j]),v=Math.Max(gx[i],gx[j]);
                if(q<u-.5 || q>v+.5 || v-u<.01)continue;
                double t=Math.Clamp((q-gx[i])/(gx[j]-gx[i]),0,1),top=ty[i]+(ty[j]-ty[i])*t,floor=gy[i]+(gy[j]-gy[i])*t;
                back=Math.Min(back,top);front=Math.Max(front,top);
                if(floor>ground){ground=floor;at=i;double slope=(gy[j]-gy[i])/(gx[j]-gx[i]);look=slope>.2?14:slope<-.2?-34:-9;}
            }
            int k=q-from;
            // Broken stone has no straight edge. It runs in short steps.
            north[k]=(int)Math.Round(back+Lattice(q/4,y)*.9);south[k]=Math.Max(north[k]+1,(int)Math.Round(front+Lattice(q/5,y+3)*.8));foot[k]=(int)Math.Round(ground+Lattice(q/5,y+7)*.9);tone[k]=look;
            seam[k]=k>0 && tone[k-1]!=look;
        }
        // Night blue under it and to the lower right.
        BlockShade(from,north,foot);
        for(int k=0;k<north.Length;k++){Rect(from+k-1,north[k]-1,3,foot[k]-north[k]+3,line);}
        for(int k=0;k<north.Length;k++){
            int q=from+k;
            Rect(q,north[k],1,south[k]-north[k]+1,Shade(c,28));
            // The upper left part of the top takes the most light.
            if(k<north.Length*3/5)Rect(q,north[k],1,Math.Max(1,(south[k]-north[k])*2/5),Shade(c,42));
            Rect(q,south[k],1,foot[k]-south[k]+1,Shade(c,tone[k]));
            Rect(q,south[k],1,1,Shade(c,tone[k]>0?58:44));
            Rect(q,foot[k]-Math.Max(1,tall/7),1,Math.Max(1,tall/7)+1,Shade(c,tone[k]-20));
            if(seam[k])Rect(q,south[k]+1,1,Math.Max(0,foot[k]-south[k]-1),Shade(c,tone[k]>tone[k-1]?tone[k]:-50));
        }
        if(half<9)return;
        // A crack goes over the front edge, and a flake has come off one face.
        int a=north.Length*(3+Next(3))/8;
        for(int j=-3;j<tall*3/5;j++){int k=Math.Clamp(a+j/4%2+j/6,0,north.Length-1);Rect(from+k,south[k]+j,1,1,Shade(c,j<0?-12:-58));}
        int b=north.Length/8+Next(Math.Max(1,north.Length/5)),wide=half/2;
        for(int i=0;i<wide;i++){int k=Math.Min(north.Length-1,b+i),d=tall/2+i/4+i/3%2;if(d<foot[k]-south[k]-3){Rect(from+k,south[k]+d,1,1,Shade(c,-48));Rect(from+k,south[k]+d+1,1,1,Shade(c,tone[k]+16));}}
    }
    // One closed shape in two flat steps. Near the stone it is dark, further out half as much.
    void BlockShade(int from,int[] north,int[] foot)
    {
        int high=height,low=0,end=north.Length-1;
        // A column at the very end can lie outside the block.
        foreach(int f in foot)if(f>0){high=Math.Min(high,f-9);low=Math.Max(low,f+4);}
        for(int y=high;y<=low;y++){
            // Where the stone stands in this row, and how far its shade goes to the right.
            int first=-1,last=-1;
            for(int k=0;k<=end;k++){
                if(foot[k]<y-4 || north[k]+4>y)continue;
                if(first<0)first=k;
                last=k;
            }
            if(first<0)continue;
            // Under the front edge it slips to the right, and at the back it starts late.
            int under=0;while(under<4 && last>=0 && foot[last]<y-under)under++;
            int slip=Math.Max(0,y-low+5),rise=Math.Min(9,(y-high)*2),step=(int)(Lattice(y/3,from)*1.4f);
            for(int a=first+slip*2;a<=last+rise+step-slip;a++)Dim(from+a,y,a<=last+4-slip?.46:.24);
        }
    }
    void Splinter(int x,int y,int a,int b,int size)
    {
        // A snapped beam. The pale end is fresh wood.
        for(int j=0;j<size+2;j++)Line(x,y-1+j,a,b-1+j,Ink,1);
        for(int j=0;j<size;j++)Line(x,y+j,a,b+j,j==0?0xc08a5c:j<size/2+1?0x8a5c42:0x5e3f34,1);
        int side=Math.Sign(a-x);
        for(int j=0;j<size;j++)Rect(side>0?a:a-3-j%3,b+j,4+j%3,1,0xe2bd86);
    }
    void Rockslide()
    {
        int earth=0x5c4d47,stone=0x7b6f7e;
        // The scar in the cliff shows where the hill let go.
        for(int j=0;j<118;j++){
            int mid=566-j*3/4+(int)(5*Noise(3,j,11)),half=17+j/4;
            for(int i=-half;i<=half;i++){
                float n=Noise(mid+i,j,6);
                if(Math.Abs(i)>half-4+3*n)continue;
                Rect(mid+i,j,1,1,Shade(earth,n>.4f?14:n<-.3f?-20:Math.Abs(i)>half-7?-26:0));
            }
        }
        // Loose earth from bank to bank.
        for(int y=26;y<151;y++)for(int x=334;x<500;x++){
            float edge=Math.Min(Math.Min(y-32,146-y)*1.1f,Math.Min(x-343,492-x)*1.2f)+9*Noise(x,y,13);
            if(edge<0)continue;
            float n=Noise(x,y,7);
            Rect(x,y,1,1,Shade(earth,edge<3?-34:n>.35f?13:n<-.35f?-17:0));
        }
        Dusk(352,146,118,6,.35);
        Splinter(372,58,352,24,6);
        int Tone(int spread=15)=>Shade(stone,Next(spread)-spread/2);
        void Rubble(int x,int y,int n,int wide){
            for(int i=0;i<n;i++){
                int a=x+Next(wide),b=y+Next(11)-5,r=3+Next(4);
                if(i%3==0)Chips(a,b,Tone());else Block(a,b,r,r-1,r,Next(30)/10.0-1.5,Next(3)-1,Tone(21));
            }
        }
        // The pile comes out of the scar on the right, and the largest blocks have run the furthest.
        Rubble(528,30,5,26);
        Block(545,38,11,8,9,.5,2,Tone());Block(521,52,14,10,13,-.4,-3,Tone());
        Block(371,60,15,10,13,.35,3,Tone());Block(404,54,11,9,10,-.7,2,Tone());
        Rubble(420,58,6,60);
        Block(487,76,19,12,18,.3,4,Tone());Block(447,69,13,11,15,-.55,-3,Tone());
        Splinter(424,86,466,38,7);
        Block(355,94,13,10,12,-.5,3,Tone());
        Rubble(366,82,6,34);Rubble(494,92,5,14);
        Block(427,108,29,17,27,-.24,-5,Tone(9));
        Splinter(392,92,358,66,6);
        Block(476,115,25,17,30,.42,6,Tone(9));
        Rubble(440,118,6,28);
        Rubble(346,112,5,30);
        // A whole pine came down with the hill.
        Fallen(350,124,92);
        Splinter(446,122,488,86,6);
        Block(383,142,24,15,20,.2,-4,Tone(9));
        Block(436,140,14,11,13,-.6,3,Tone());Block(462,146,11,8,10,.5,-2,Tone());Block(490,142,14,10,15,-.3,3,Tone());
        Block(352,144,10,8,9,-.4,2,Tone());
        Rubble(404,146,7,30);Rubble(470,150,6,26);Rubble(342,149,4,20);
        for(int i=0;i<34;i++){int x=346+Next(140),y=149+Next(9);Rect(x,y+1,4,2,Shade(0x7f6a52,-46));Rect(x,y,3,2,Shade(stone,Next(30)-8));}
    }
}
