using System;
using System.Numerics;

static class SceneryChecks
{
    public static void Run()
    {
        foreach(var (shop,x,oldY,front) in new[]{
            (Visit.Place.Bakery,202,164,180),(Visit.Place.Store,240,158,168),
            (Visit.Place.Apothecary,214,156,161)})
        {
            var save=Visit.Resume($"{{\"Version\":1,\"Place\":{(int)shop},\"X\":{x},\"Y\":{oldY},\"Facing\":\"n\",\"Coins\":3,\"Mill\":{{\"Room\":-1,\"X\":297,\"Y\":227,\"Weight\":180}}}}");
            if(save.Feet.Y!=front || save.Target=="")throw new Exception($"Counter recovery: {shop}");
            for(int i=0;i<120;i++)save.Step(1f/60,new Vector2(1,-1),false);
            if(save.Feet.Y<front)throw new Exception($"Diagonal counter: {shop}");
        }
        var mill=new MillRoute();
        foreach(var (x,y,dx,dy) in new[]{(337,145,1,0),(398,145,-1,0),(368,119,0,1),(368,164,0,-1)})
        {
            mill.Restore(new(1,x,y,111,MillRoute.LiftTicks,false));
            mill.Step(dx,dy);
            if(!mill.Map)throw new Exception("Unreachable map");
            mill.Step(dx,dy);
            if((mill.X,mill.Y)!=(x+dx,y+dy))throw new Exception("Walked through pedestal");
        }
        mill.Restore(new(1,368,152,111,MillRoute.LiftTicks,true));
        if(mill.Y!=163 || !mill.Map)throw new Exception("Pedestal recovery");
        Console.WriteLine("PASS counters, four pedestal edges, old save recovery");
    }
}
