using System;

public partial class Room
{
    void DrawFirstLoot(int ox,int oy)
    {
        foreach(var (at,time,room) in visit.Fragments){
            if(room!=visit.LootRoom)continue;
            float t=1-time/.48f;
            for(int i=0;i<22;i++){
                int x=(int)at.X-ox+(int)((i*37%35-17)*(1+t));
                int y=(int)at.Y-oy-(int)((i*13%36)*(1-t*t)+9*Math.Sin(t*Math.PI));
                Box(x,y,t>.75f?2:4,3,i%3==0?"ffc775":i%3==1?"965242":"382132");
            }
        }
        foreach(var p in visit.Progress.Prizes.Values){
            if(p.Room!=visit.LootRoom)continue;
            int x=(int)p.X-ox,y=(int)p.Y-oy;
            if(y<0 || y>290 || x<0 || x>480)continue;
            Oval(x,y,6,2,"382538");
            y+=(int)(2*Math.Sin(clock*5));
            if(p.Gold){ItemIcons.Draw(frame,"coin",x,y-9);continue;}
            Box(x-5,y-12,4,5,"fd5a55");Box(x+1,y-12,4,5,"fd5a55");
            for(int j=0;j<5;j++)Box(x-5+j,y-9+j,10-j*2,1,"ca2351");
            Box(x-4,y-11,2,2,"fff1bc");
        }
    }
}
