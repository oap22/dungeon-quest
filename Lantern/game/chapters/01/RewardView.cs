using Godot;
using System;

public partial class Room
{
    // Gold or red light circles the traveller, then a label names the gift.
    void DrawRewards(int x,int y,bool front)
    {
        int row=0;
        foreach(var gift in visit.Rewards){
            float t=gift.Age/Visit.RewardSeconds,fade=Math.Clamp((1-t)*4,0,1);
            string[] ink=gift.Kind switch{"coin"=>new[]{"fff3b8","ffd25e","c98a2c"},"heart"=>new[]{"ffd0c8","fd5a55","a52342"},_=>new[]{"f2fbff","9fd6f0","4f86b0"}};
            string edge=gift.Kind=="coin"?"6b3d14":gift.Kind=="heart"?"4a1026":"1c3350";
            // Two passes: a dark edge keeps the light readable on grass and sand.
            for(int pass=0;pass<2;pass++)for(int arm=0;arm<3;arm++)for(int k=19;k>=0;k--){
                float turn=gift.Age*7+arm*MathF.Tau/3-k*.085f+row*.6f;
                if(MathF.Sin(turn)>0!=front || k>19*fade)continue;
                float radius=24-4*t,rise=3+40*Math.Clamp(t*1.2f,0,1)-k*.45f;
                int size=k<3?4:k<9?3:k<15?2:1;
                int a=x+(int)(MathF.Cos(turn)*radius)-size/2,b=y-(int)rise+(int)(MathF.Sin(turn)*8)-size/2;
                if(pass==0)Box(a-1,b-1,size+2,size+2,edge);
                else Box(a,b,size,size,ink[k<3?0:k<10?1:2]);
            }
            if(front){
                if(t<.5f)frame.Glow(x,y-20,30,30,Canvas.Ink(ink[1]),.5f*(1-t*2));
                bool item=gift.Kind is not ("coin" or "heart");
                string words=item?Inventory.Name(gift.Kind):"+"+gift.Amount;
                int w=Width(words),lift=(int)(9*Math.Min(1,t*4)),top=y-66-lift-row*17,left=x-(w+16)/2;
                if(fade>.35f){
                    Box(left-4,top-4,w+23,16,"2f1f24");Box(left-3,top-3,w+21,14,ink[2]);Box(left-2,top-2,w+19,12,"2a1826");
                    if(gift.Kind=="heart"){
                        Box(left,top,4,4,"fd5a55");Box(left+5,top,4,4,"fd5a55");
                        for(int j=0;j<5;j++)Box(left+j,top+3+j,9-j*2,1,"fd5a55");
                        Box(left+1,top+1,2,1,"ffd0c8");
                    }else if(gift.Kind=="coin"){Oval(left+4,top+4,4,4,"c98a2c");Oval(left+4,top+4,3,3,"ffd25e");Box(left+3,top+2,1,4,"fff3b8");}
                    else Diamond(left+4,top+4,"9fd6f0");
                    Label(words,left+14,top,"gold");
                }
            }
            row++;
        }
    }
}
