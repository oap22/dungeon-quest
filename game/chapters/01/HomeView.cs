using Godot;
using System;

public partial class Room
{
    Canvas cart;
    void HarvestCart(int x,int y)
    {
        if(x<View.Left-40 || x>=View.Right+40 || y<View.Top || y>=View.Bottom+45)return;
        frame.CastBlock(x-22,y,44,9,16);frame.Contact(x+2,y,30,6);
        cart??=Cart();
        frame.BlendRect(cart,new(-40,-60,80,70),new(x-40,y-60));
    }
    // A cart full of sheaves, painted once. (0,0) is the ground below its middle.
    static Canvas Cart()
    {
        var g=new Canvas(80,70,40,60);
        const int x=0,y=0;
        Dab(g,x-24,y-25,48,21,"3d2522");
        for(int i=0;i<5;i++){
            int a=x-20+i*10,b=y-28-(i*7)%9;
            for(int j=-4;j<=4;j++){
                Reed(a,y-14,a+j,b+j*j/3,2,j%2==0?"d79029":"f9c554");
                Dab(g,a+j,b+j*j/3,1,4,"ffde70");
            }
            Dab(g,a-3,b+11,7,3,"92602d");
        }
        for(int i=0;i<3;i++){
            Dab(g,x-23,y-20+5*i,46,4,"93542e");
            Dab(g,x-23,y-20+5*i,46,1,"c88342");
        }
        for(int d=-1;d<=1;d+=2){
            int a=x+d*16;
            Wheel(a,y-6,7,8,"30222a");
            Wheel(a,y-6,5,6,"6f4229");
            Dab(g,a-1,y-11,3,11,"c18547");Dab(g,a-5,y-7,11,3,"ad6634");
            Dab(g,a-1,y-7,3,3,"493036");
        }
        return g;
        void Reed(int a,int b,int u,int v,int size,string ink)
        {
            int steps=Math.Max(1,Math.Max(Math.Abs(u-a),Math.Abs(v-b)));
            for(int i=0;i<=steps;i++)Dab(g,a+(u-a)*i/steps-size/2,b+(v-b)*i/steps-size/2,size,size,ink);
        }
        void Wheel(int a,int b,int w,int h,string ink)
        {
            for(int i=-h;i<=h;i++){int r=(int)(w*Math.Sqrt(1-i*i/(float)(h*h)));Dab(g,a-r,b+i,2*r+1,1,ink);}
        }
    }

    void DrawDream()
    {
        float t=visit.Time;
        DreamHall(visit.Scene==Visit.Beat.SecondDream?3:1,150,.49f,i=>{
            float a=i*MathF.Tau/7+1.57f;
            return new(240+(int)(188*Math.Cos(a)),142+(int)(92*Math.Sin(a)));
        });
        float swell=(float)(Math.Max(0,t-3)*Math.Sin(t*6));
        int lift=(int)swell;
        // A worn seal over the dark. It bulges, cracks and lets a cold light through.
        Oval(240,152,50+lift,20+lift,"0b0918");Oval(240,151,47+lift,18+lift,"4b4863");
        Oval(240,152,44+lift,16+lift,"25233a");Oval(240,153,34+lift,11+lift,"050611");
        if(t>3){
            int glow=Math.Clamp((int)(9+swell*2),4,20);
            Oval(240,155+Math.Abs(lift)/2,glow+8,glow/3,"2a1f4c");Oval(240,155+Math.Abs(lift)/2,glow,glow/5+1,"6b4a9c");
            foreach(var (a,b,u,v) in new[]{(200,150,172,143),(172,143,152,149),(281,157,306,165),(306,165,330,161),(262,168,272,184),(214,137,205,127)}){
                Stroke(a,b,u,v+lift/2,3,"050611");Stroke(a,b+1,u,v+1+lift/2,1,"6b4a9c");
            }
        }
        if(t is >5.7f and <5.85f)frame.Wash(Canvas.Ink("c3c4cf"),.5f*FlashPart);
        if(t>4)Prompt(visit.Scene==Visit.Beat.SecondDream?"The floor rises and falls like a chest.":"Something moves beneath the stone.",Foot(249),false);
    }

    // A sheet of paper held over the scene in its own pool of shade, painted once.
    static Canvas Sheet(Rect2I area)
    {
        var page=new Canvas();
        for(int i=0;i<4;i++)page.FillRect(area.Grow(46-i*13),new Color(.04f,.045f,.11f,.18f+i*.13f));
        page.FillRect(new(area.Position+new Vector2I(6,7),area.Size),new Color(.03f,.03f,.08f,.8f));
        page.FillRect(area.Grow(1),Canvas.Ink("4a2d32"));
        SatchelScreen.Parchment(page,area);
        page.FillRect(new(area.Position+new Vector2I(3,2),new(area.Size.X-8,1)),Canvas.Ink("f7dfae"));
        return page;
    }

    Canvas region;
    bool regionFlooded;
    void DrawParchment()
    {
        if(region==null || regionFlooded!=visit.Flooded)PaintRegion(new(72,Head(14),336,184));
        frame.Blend(region);
    }
    void PaintRegion(Rect2I area)
    {
        regionFlooded=visit.Flooded;
        region=Sheet(area);
        int top=area.Position.Y;
        void Ink(int x,int y,int w,int h,string hex)=>region.FillRect(new(x,top+y,w,h),Canvas.Ink(hex));
        void Road(int x,int y,int u,int v)
        {
            int n=Math.Max(Math.Abs(u-x),Math.Abs(v-y));
            for(int i=0;i<=n;i++)if(i%7<5)Ink(x+(u-x)*i/n-1,y+(v-y)*i/n+(int)(2*Math.Sin(i*.13)),3,2,"8a552f");
        }
        int River(int x)=>126+(int)(Math.Sin(x*.036)*7);
        for(int x=78;x<402;x++){
            int y=River(x);
            Ink(x,y-1,1,9,"8d7a55");Ink(x,y,1,7,"5b8a86");Ink(x,y+1,1,2,"86b0a2");Ink(x,y+5,1,2,"44706f");
            if(x%17<6)Ink(x,y+3,1,1,"b9d2bb");
        }
        Road(239,150,239,96);Road(239,96,150,70);Road(239,96,330,70);
        if(visit.Flooded){
            Road(239,96,239,44);Road(239,44,140,34);Road(239,44,340,34);
            // Storm coast along the north.
            for(int x=80;x<400;x++){
                int h=14+(int)(3*Math.Sin(x*.07)+2*Math.Sin(x*.19));
                Ink(x,4,1,h,"6d9691");Ink(x,4,1,h/2,"557f80");Ink(x,4+h,1,1,"7a6a4c");Ink(x,5+h,1,1,"efd49b");
            }
            for(int i=0;i<16;i++)Ink(88+i*61%300,8+i*5%8,7,1,"a9c8b6");
        }
        else for(int i=0;i<15;i++){
            // Unnamed hills beyond the valley.
            int x=88+i*113%293+i%3*4,y=10+(i*i*7+i*5)%43;
            for(int j=0;j<11;j++){int h=j<6?j*(11-j)/5:(10-j)*(j+1)/5;Ink(x+j,y+8-h,1,1,"a9793f");Ink(x+j,y+9-h,1,2,j<5?"e6c58a":"c89a5c");}
            Ink(x+12,y+8,4,1,"b48a55");
        }
        // Weald to the west, peaks to the east. Rows run from back to front.
        for(int i=0;i<30;i++){
            int row=i/10,x=100+i%10*11+row*5,y=66+row*11+i*7%4;
            Ink(x-4,y+17,14,3,"b48a55");Ink(x-1,y+12,3,6,"5d3d2c");
            for(int j=0;j<14;j++){
                int w=1+j/2-(j%5==4?1:0);
                Ink(x-w-1,y+j,2*w+3,1,"2c3a2f");Ink(x-w,y+j,2*w+1,1,"3f5a38");Ink(x-w,y+j,w,1,j%5<2?"93a04b":"66803d");
            }
        }
        for(int i=0;i<9;i++){
            int row=i/5,x=302+i%5*20+row*10,y=60+row*17+i*7%5,size=20-i*5%5;
            for(int j=0;j<=size;j++){
                int w=j*4/5;
                Ink(x-w-1,y+j,2*w+3,1,"4a2f33");Ink(x-w,y+j,w+j%4/2,1,j<6?"fff2cf":"c98552");Ink(x+j%4/2,y+j,w-j%4/2+1,1,j<5?"d6c4ad":"874b3b");
            }
            Ink(x-size*4/5,y+size+1,size*2,2,"b48a55");
        }
        for(int i=0;i<9;i++)Ink(231,River(238)-3+i*2,17,2,i%2==0?"6e472f":"b5753f");
        Ink(230,River(238)-4,2,18,"4a2f2a");Ink(247,River(238)-4,2,18,"4a2f2a");
        foreach(var (x,y) in new[]{(212,143),(238,147),(264,142)}){
            Ink(x-8,y+9,22,3,"b48a55");Ink(x-7,y-1,15,11,"4a2f2a");Ink(x-6,y,8,9,"d9a867");Ink(x+2,y,5,9,"a87345");
            for(int j=0;j<9;j++){Ink(x-j-1,y-9+j,2*j+3,1,"4a2028");Ink(x-j,y-9+j,j+1,1,"c4553a");Ink(x+1,y-9+j,j,1,"8d342c");}
            Ink(x-2,y+4,4,5,"4e3529");Ink(x+4,y+3,2,2,"ffd98a");
        }
        // Compass rose in the free corner.
        for(int j=-9;j<=9;j++){
            int w=(9-Math.Abs(j))/3;
            Ink(98-w,158+j,2*w+1,1,j<0?"a03f35":"6e472f");Ink(98+j,158-w,1,2*w+1,"6e472f");
        }
        Ink(97,157,3,3,"f7dfae");
        void Key(string text,int x,int y)
        {
            int w=Width(text)+12;
            Ink(x-w/2+1,y-3,w,15,"a97c49");Ink(x-w/2,y-4,w,15,"5d3d2c");Ink(x-w/2+1,y-3,w-2,13,"f0d49c");Ink(x-w/2+1,y-3,w-2,1,"fff0c8");
            PrintOn(region,text,x-w/2+6,top+y,"dark");
        }
        if(visit.Flooded){Key("Reach",140,30);Key("Expanse",340,30);Key("Coast",239,24);}
        Key("Weald",146,107);Key("Peaks",346,106);Key("Willowbrook",239,166);
    }
}
