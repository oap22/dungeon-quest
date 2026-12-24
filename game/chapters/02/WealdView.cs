using System;
using Godot;

// Travellers, the hollow tree, Tobin's oak and the sealed stairs.
public partial class Room
{
    partial void WealdStands(string area,Action<int,Action> stand)
    {
        foreach(var one in Visit.Wayfarers)if(one.Area==area){
            int x=(int)one.At.X,y=(int)one.At.Y;
            stand(y,()=>{
                Person(one.Name,one.Art,x,y);
                if(one.Name=="Hesper"){
                    Actor("10",x+21,y+2);
                    // What they could carry: a tied bundle and a pot.
                    int a=x-21-cx,b=y+1-cy;
                    frame.Contact(a+2,b,10,3,.5f);
                    Oval(a,b-6,9,7,"2b2028");Oval(a,b-6,8,6,"8f4f45");Oval(a-2,b-8,5,3,"b8705a");Box(a-2,b-15,4,4,"2b2028");Box(a-1,b-14,3,3,"b8705a");
                    Box(a+7,b-6,8,7,"2b2028");Box(a+8,b-5,6,5,"5f6577");Box(a+8,b-5,2,5,"8f97a8");
                }
                if(one.Name=="Bryn"){
                    // The axe rests in a cut root.
                    int a=x+20-cx,b=y+2-cy;
                    frame.Contact(a,b,12,3,.5f);
                    Oval(a,b-4,12,5,"2b2028");Oval(a,b-5,11,4,"5d4438");Oval(a-3,b-6,6,2,"86624c");
                    Stroke(a+1,b-9,a+9,b-23,2,"9c6b45");Box(a-4,b-13,7,5,"2b2028");Box(a-3,b-12,5,3,"a8b0bd");
                }
            });
        }
        CopyStands(area,stand);
        PeaksStands(area,stand);
        if(area=="deepwood")stand((int)Visit.Oak.Y,()=>YoungOak((int)Visit.Oak.X-cx,(int)Visit.Oak.Y-cy));
        if(visit.ClosedPass)stand(Visit.SlideFoot-4,()=>SlideSign(434-cx,Visit.SlideFoot-2-cy));
    }
    void SlideSign(int x,int y)
    {
        const string words="Road shut";
        int w=Width(words)+14;
        frame.CastBlock(x-w/2+4,y,w-8,3,12);
        foreach(int a in new[]{x-w/2+6,x+w/2-10}){Box(a-1,y-27,6,28,"2f1f24");Box(a,y-26,4,26,"8a5a3c");Box(a,y-26,1,26,"cf9660");}
        Box(x-w/2-1,y-31,w+2,18,"2f1f24");Box(x-w/2,y-30,w,16,"b9483a");Box(x-w/2,y-30,w,2,"e08064");Box(x-w/2,y-16,w,2,"7c2c30");
        foreach(int a in new[]{x-w/2+2,x+w/2-4})Box(a,y-23,2,2,"ffd9a0");
        Label(words,x-Width(words)/2,y-26);
        // A warning lamp hangs from the right post.
        int u=x+w/2+5;
        Box(u-5,y-29,7,2,"2f1f24");Box(u-2,y-27,6,9,"2f1f24");Box(u-1,y-26,4,7,"ff7a3c");Box(u,y-25,2,4,"ffe9a0");
        frame.Glow(u,y-21,30,24,Canvas.Ink("ff6a35"),.24f+.04f*MathF.Sin(clock*5));
    }
    void YoungOak(int x,int y)
    {
        bool dawn=visit.Progress.Blessed,alive=dawn || visit.Progress.Taken.Contains("grove:Relic of Growth");
        Oval(x,y-2,18,8,"2a2226");Oval(x,y-2,16,7,alive?"5a4334":"463a38");Oval(x-3,y-4,9,3,alive?"755742":"574845");
        for(int i=0;i<12;i++){
            float a=i*MathF.Tau/12;
            int u=x+(int)MathF.Round(16*MathF.Cos(a)),v=y-2+(int)MathF.Round(7*MathF.Sin(a));
            Oval(u,v,4,3,"241e27");Oval(u,v-1,3,2,i%3==0?"8a8086":"776d76");Box(u-2,v-2,3,1,"b5a9a4");
        }
        // A stake and a loop of twine keep the stem upright.
        Box(x+7,y-21,4,19,"2b2028");Box(x+8,y-20,2,18,"a97b52");Box(x+8,y-20,1,18,"d0a070");
        string bark=alive?"8a5f40":"7d7276",dark=alive?"4d332a":"40383f";
        int top=dawn?y-44:y-34;
        // Outline every limb first, so the thin twigs read against the road.
        var limbs=new[]{(x-1,y-4,x,y-17,3),(x,y-17,x-1,top,2),(x,y-15,x-8,y-22,1),(x-8,y-22,x-9,y-28,1),(x,y-20,x+7,y-28,1),(x-1,y-26,x-5,y-32,1)};
        foreach(var (a,b,c,d,s) in limbs){Stroke(a-1,b,c-1,d,s,"241e27");Stroke(a+1,b,c+1,d,s,"241e27");Stroke(a,b-1,c,d-1,s,"241e27");}
        foreach(var (a,b,c,d,s) in limbs)Stroke(a,b,c,d,s,bark);
        Box(x+1,y-15,1,11,dark);
        Box(x-1,y-13,10,1,"e0cda0");
        if(!alive){
            // Black roots hold the stem, and its two leaves lie in the soil.
            Stroke(x-12,y-1,x-2,y-7,2,"1f1a28");Stroke(x+11,y,x,y-5,2,"1f1a28");Stroke(x-3,y-8,x+2,y-12,1,"55304f");
            Box(x-9,y,4,2,"8a5a35");Box(x+6,y+1,4,2,"7a4d32");
            return;
        }
        void Leaf(int a,int b,int side){Oval(a+side*3,b,4,3,"234a30");Oval(a+side*3,b-1,3,2,"6fb45a");Box(a+side*3-2,b-2,3,1,"c4ec8a");}
        Leaf(x,top,-1);
        if(dawn){Leaf(x,top+2,1);Leaf(x-9,y-28,-1);Leaf(x-5,y-32,-1);Leaf(x+7,y-28,1);Leaf(x-7,y-21,-1);}
        int spark=(int)(clock*4)%14;
        if(spark<4)Box(x-6+spark,top-5-spark,1,1,"f4ffc4");
    }
    // Two eyes open in the hollow giant west of the Deepwood road. They follow the traveller.
    partial void HollowEyes()
    {
        int x=55-cx,y=288-cy;
        if(x<View.Left-30)return;
        bool dawn=visit.Progress.Blessed,late=visit.Fallen>=6,near=visit.Target==Visit.Eyes || visit.Speaker=="Hollow tree";
        float beat=clock%5.3f;
        int open=beat<.12f?0:beat<.24f?1:2;
        int look=Math.Clamp((int)((visit.Feet.X-55)/36),-1,1),down=visit.Feet.Y>296?1:0;
        string rim=dawn?"b8842c":late?"7a3aa0":"1f8a74",iris=dawn?"ffd45c":late?"d89aff":"8affd8";
        if(open>0)frame.Glow(x+1,y,near?26:19,near?17:12,Canvas.Ink(iris),near?.34f:.2f);
        foreach(int side in new[]{-5,6}){
            int a=x+side;
            if(open==0){Box(a-3,y,6,1,rim);continue;}
            Oval(a,y,4,open==2?4:2,rim);Oval(a,y,3,open==2?3:1,iris);
            Box(a-1+look,y-open+down,2,open*2,"0c0a16");
            if(open==2)Box(a-2,y-2,1,1,"ffffff");
        }
    }
    // Closed, the stair is a lid that shows what holds it. Open, the lid lies in pieces beside the steps.
    partial void Stairway(string area)
    {
        int x=(int)Visit.Stair.X-cx,y=(int)Visit.Stair.Y-cy;
        if(visit.StairOpen){SunkenStair(x,y);Remains(area,x,y);return;}
        SunkenStair(x,y,false);
        // Iron bars over the dark.
        Box(x-22,y-19,44,26,"14121d");
        for(int i=0;i<6;i++){int a=x-20+i*8;Box(a-1,y-19,4,25,"0e0c15");Box(a,y-19,2,25,"5b5f6e");Box(a,y-19,1,25,"8d93a2");}
        foreach(int b in new[]{y-13,y-1}){Box(x-22,b-1,44,4,"0e0c15");Box(x-22,b,44,2,"6b7080");Box(x-22,b,44,1,"9aa0ae");}
        switch(area){
            case "deepwood":
                for(int k=0;k<4;k++)for(int i=0;i<62;i++){
                    int a=x-31+i,b=y-8+(int)MathF.Round((9+k%2*3)*MathF.Sin(i*.115f+k*1.7f));
                    Box(a,b-1,2,4,"120e18");Box(a,b,2,2,k%2==0?"3a2742":"4d3040");Box(a,b,1,1,"7d5468");
                    if((i+k*3)%9==0){int s=(i+k)%2==0?-1:1;Box(a,b+s*3,1,2,"120e18");Box(a,b+s*2,1,2,"c79a9a");}
                }
                foreach(var (i,j) in new[]{(-17,-13),(9,-3),(20,-15)}){Oval(x+i,y+j,4,3,"2a0f1e");Oval(x+i,y+j,3,2,"9a2f4a");Box(x+i-1,y+j-1,2,1,"e0708a");}
                break;
            case "mines":
                Oval(x,y-6,25,12,"15121a");Oval(x,y-7,24,11,"3f3a45");Oval(x-5,y-10,15,5,"59525e");
                Stroke(x-15,y-8,x-4,y-4,2,"ff8a3c");Stroke(x-4,y-4,x+6,y-10,2,"d9562c");Stroke(x+6,y-10,x+17,y-6,1,"ff8a3c");
                for(int i=0;i<3;i++)Stroke(x-9+i*3,y-13,x-5+i*3,y-10,1,"b8b0b8");
                break;
            case "graveyard":
                for(int i=0;i<5;i++){Box(x-22,y-19+i*5,44,5,"231a20");Box(x-22,y-19+i*5,44,4,i%2==0?"5f4a42":"6f574b");Box(x-22,y-19+i*5,44,1,"8f7360");}
                Box(x-15,y-19,4,25,"3a3f4c");Box(x+11,y-19,4,25,"3a3f4c");
                Oval(x,y-6,9,6,"0d1c2c");Oval(x,y-6,7,4,"2d6b82");Ring(new(x+cx,y-6+cy),5,"9aa7ae");
                Box(x-20,y+2,9,3,"3f7a5a");Box(x+8,y-17,11,3,"3f7a5a");
                break;
            case "glassdunes":
                Box(x-22,y-19,44,25,"5e3d30");Box(x-21,y-18,42,23,"b07c50");Box(x-21,y-18,42,1,"e6bb80");
                for(int i=0;i<12;i++){float a=i*MathF.Tau/12;Stroke(x+(int)(9*MathF.Cos(a)),y-7+(int)(5*MathF.Sin(a)),x+(int)(18*MathF.Cos(a)),y-7+(int)(9*MathF.Sin(a)),1,"6e4634");}
                Oval(x,y-7,8,5,"6e4634");Oval(x,y-7,7,4,"e8b04c");Oval(x-1,y-8,4,2,"fff0a8");
                break;
            case "glacier":
                Box(x-22,y-19,44,25,"3a6f96");Box(x-21,y-18,42,23,"8fcbe4");
                for(int i=0;i<4;i++)Stroke(x-18+i*11,y+3,x-9+i*11,y-17,i%2+1,i%2==0?"d8f6ff":"b4e2f2");
                Stroke(x+2,y-17,x-3,y-7,1,"4f8db2");Stroke(x-3,y-7,x+5,y+2,1,"4f8db2");
                break;
            default:
                Box(x-22,y-19,44,25,"2a2834");Box(x-21,y-18,42,23,"6a6778");Box(x-21,y-18,42,1,"a5a1b2");
                Oval(x,y-7,12,9,"3b3947");Oval(x,y-7,11,8,"8a8698");
                Box(x-2,y-14,4,4,"3b3947");Box(x-4,y-10,7,6,"3b3947");Box(x-6,y-4,11,2,"3b3947");Box(x+5,y-13,1,11,"e2c27a");Box(x+3,y-10,5,1,"e2c27a");
                break;
        }
    }
    void Remains(string area,int x,int y)
    {
        // Pieces of the lid lie around the kerb.
        string tone=area switch{"deepwood"=>"3a2742","mines"=>"4a434f","graveyard"=>"6f574b","glassdunes"=>"b07c50","glacier"=>"a8dcee",_=>"6a6778"};
        foreach(var (i,j,w,h) in new[]{(-45,6,10,5),(-40,0,6,4),(-37,11,7,4),(35,8,9,5),(43,3,5,4),(37,14,5,3)}){
            frame.Contact(x+i+w/2+1,y+j+h,w/2+2,2,.45f);
            Box(x+i-1,y+j,w+2,h,"17131e");Box(x+i,y+j-1,w,h,"17131e");Box(x+i,y+j,w,h-1,tone);Box(x+i,y+j,w-2,1,"cbbcb4");
        }
        if(area=="deepwood")for(int i=0;i<4;i++){Stroke(x+30+i*2,y+9-i*8,x+38-i,y+4-i*8,2,"3a2742");Box(x+37-i,y+3-i*8,2,1,"ff9a4c");}
    }
}
