using System;
using Godot;

// Light comes from the upper left everywhere. Shadows fall down and to the right.
public sealed partial class Canvas
{
    static readonly uint shade=Pack(new Color("12142b"));
    // A shadow keeps some colour of the ground and leans towards night blue.
    static uint Dim(uint pixel,float amount)
    {
        int keep=(int)(256*(1-amount));
        uint rb=(pixel&0xff00ff)*(uint)keep>>8&0xff00ff,g=(pixel&0xff00)*(uint)keep>>8&0xff00;
        return Mix(rb|g|pixel&0xff000000,shade,(int)(amount*70));
    }

    /// <summary>Darken the ground directly under a body.</summary>
    public void Contact(int x,int y,int rx,int ry,float amount=.42f)
    {
        for(int j=-ry;j<=ry;j++)for(int i=-rx;i<=rx;i++){
            float d=i*i/(rx*rx+.6f)+j*j/(ry*ry+.6f);
            if(d>1)continue;
            int at=At(x+i,y+j);
            // Two flat steps keep the edge in the pixel style.
            if(at>=0)pixels[at]=Dim(pixels[at],d<.5f?amount:amount*.62f);
        }
    }

    /// <summary>Project the outline of a sprite onto the ground.</summary>
    /// <param name="source">Sprite sheet.</param>
    /// <param name="crop">Cell in the sheet.</param>
    /// <param name="at">Top left corner of the drawn cell.</param>
    /// <param name="feet">Row of the cell that touches the ground.</param>
    /// <param name="amount">Darkness at the feet. The far end is lighter.</param>
    /// <param name="length">Shadow length as a part of the sprite height.</param>
    public void Cast(Image source,Rect2I crop,Vector2I at,int feet,float amount=.38f,float length=.58f,int solid=128)
    {
        var sheet=Read(source);
        int width=source.GetWidth(),reach=(int)(feet*length);
        for(int row=0;row<reach;row++){
            int from=crop.Position.Y+feet-1-(int)((row+.5f)/length);
            if(from<crop.Position.Y)break;
            int shift=(int)(row*1.15f);
            float ink=amount*(1-.45f*row/reach);
            for(int i=0;i<crop.Size.X;i++){
                if(sheet[from*width+crop.Position.X+i]>>24<solid)continue;
                int to=At(at.X+i+shift,at.Y+feet-1+row/2);
                if(to>=0 && (row%2==0))pixels[to]=Dim(pixels[to],ink);
            }
        }
    }

    /// <summary>Cast the shadow of an upright block, such as a house or a wall.</summary>
    /// <param name="x">Left edge of the block.</param>
    /// <param name="y">Ground line at the front of the block.</param>
    /// <param name="width">Block width.</param>
    /// <param name="depth">Ground depth behind the front line.</param>
    /// <param name="reach">Shadow length on the ground.</param>
    /// <param name="amount">Darkness.</param>
    public void CastBlock(int x,int y,int width,int depth,int reach,float amount=.36f)
    {
        // Union of the footprint moved along the light. The block itself stays lit.
        for(int j=y-depth;j<y+reach/2;j++)for(int i=x;i<x+width+reach;i++){
            if(i<x+width && j<y)continue;
            float first=Math.Max(Math.Max(0,i-x-width+1),(j-y+1)*2),last=Math.Min(Math.Min(reach,i-x),(j-y+depth)*2);
            if(first>last)continue;
            // Break up the far edge so it does not read as a ruler line.
            float end=(reach-first)/Math.Max(1,reach*.2f)+(i*7+j*13)%5*.12f;
            int at=At(i,j);
            if(at>=0 && end>.3f)pixels[at]=Dim(pixels[at],end<1?amount*.6f:amount);
        }
    }

    /// <summary>Add a pool of light in flat steps, brighter towards the middle.</summary>
    /// <param name="pure">Bright surfaces keep their hue: no channel is cut off before the others.</param>
    /// <param name="spare">Pixels inside this area for which it says true stay as they are, such as the pane that the light comes from.</param>
    public void Glow(int x,int y,int rx,int ry,Color color,float amount,bool pure=false,Func<int,int,bool> spare=null)
    {
        int r=(int)(color.R*255),g=(int)(color.G*255),b=(int)(color.B*255);
        for(int j=-ry;j<=ry;j++)for(int i=-rx;i<=rx;i++){
            float d=1-MathF.Sqrt(i*i/(float)(rx*rx)+j*j/(float)(ry*ry));
            if(d<=0)continue;
            int at=At(x+i,y+j);
            if(at<0 || spare!=null && spare(x+i,y+j))continue;
            // An ordered pattern hides the steps between the bands.
            float level=MathF.Floor(d*7+((x+i&1)*2+(y+j&1)*3&3)*.25f)/7;
            int w=(int)(Math.Min(1,level)*amount*256);
            uint p=pixels[at];
            // Light multiplies the surface, so dark joints stay dark.
            int R=(int)(p&255),G=(int)(p>>8&255),B=(int)(p>>16&255);
            R+=(R+24)*r*w/65536;G+=(G+24)*g*w/65536;B+=(B+24)*b*w/65536;
            int top=Math.Max(R,Math.Max(G,B));
            if(top>255){
                if(pure){R=R*255/top;G=G*255/top;B=B*255/top;}
                else{R=Math.Min(255,R);G=Math.Min(255,G);B=Math.Min(255,B);}
            }
            pixels[at]=(uint)(R|G<<8|B<<16)|p&0xff000000;
        }
    }

    /// <summary>Darken the window corners so the eye stays near the traveller.</summary>
    public void Vignette(float amount)
    {
        if(corners==null){
            corners=new byte[pixels.Length];
            for(int y=0;y<Height;y++)for(int x=0;x<Width;x++){
                float u=(x-Width/2f)/(Width/2f),v=(y-Height/2f)/(Height/2f);
                float d=Math.Clamp((u*u*.8f+v*v*.75f-.55f)/.95f,0,1);
                corners[y*Width+x]=(byte)(255*MathF.Floor(d*10+((x&1)*2+(y&1)*3&3)*.25f)/10.75f);
            }
        }
        for(int i=0;i<pixels.Length;i++)
            if(corners[i]>0)pixels[i]=Dim(pixels[i],amount*corners[i]/255);
    }
    byte[] corners;
}
