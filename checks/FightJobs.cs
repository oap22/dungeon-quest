using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;

/// <summary>Fights for a trainer outside C#, such as tools/gpu_school.py. The rules and the nets that fight stay here, so there is no second copy of them.
/// QUEST_JOBS names a JSON file with a list of jobs. With QUEST_JOBS=- this process stays: every line that it reads is such a list, and it writes "done" and the file name
/// after each job. Every job names a net by Kind, Shape and Net, a file with its Weights. The jobs do not wait for each other, so none may read what another one writes.</summary>
static class FightJobs
{
    /// <param name="Do">"plans" writes the sizes of the boss and of every design. "gather" writes practice fights, with a blank net if there is no Net. "answers" writes the guess for every scored choice of a pool.
    /// "grade" measures the net on new opponents.</param>
    sealed record Job(string Do,string Out,string Kind=null,Dictionary<string,int> Shape=null,string Net=null,int First=0,int People=0,float Curiosity=.35f,string Pool=null,float Skill=0,bool Real=false);

    /// <summary>So many jobs run at the same time, each on all cores. The last few opponents of a job can fight for long, and the next job uses the cores that wait for them.</summary>
    const int Hands=2;
    internal static void Run(string file)
    {
        var pupil=BossSchool.Pick();
        using var jobs=new BlockingCollection<Job>();
        ExceptionDispatchInfo broken=null;
        void Work()
        {
            foreach(var job in jobs.GetConsumingEnumerable()){
                if(broken!=null)return;
                try{Do(pupil,job);}catch(Exception e){
                    broken??=ExceptionDispatchInfo.Capture(e);
                    // Somebody waits for this job, and nobody else ends the reading.
                    if(file=="-"){Console.Error.WriteLine(e);Environment.Exit(1);}
                    return;
                }
                if(file=="-")lock(jobs){Console.WriteLine("done "+job.Out);Console.Out.Flush();}
            }
        }
        // Threads of their own, because a hand without a job would take one away from the fights.
        var hands=Enumerable.Range(0,Hands).Select(_=>new Thread(Work){IsBackground=true}).ToArray();
        foreach(var hand in hands)hand.Start();
        void Add(string list){foreach(var job in JsonSerializer.Deserialize<Job[]>(list))jobs.Add(job);}
        if(file=="-")while(Console.ReadLine() is {} line)Add(line);else Add(File.ReadAllText(file));
        jobs.CompleteAdding();
        foreach(var hand in hands)hand.Join();
        broken?.Throw();
    }
    static void Do(BossSchool.Pupil pupil,Job job)
    {
        var foe=pupil.Plan;
        void Fight(Func<Brain> make)
        {
            NetSchool.Write(NetSchool.Gather(pupil,make,job.First,job.People,job.Curiosity),job.Out+".part");
            File.Move(job.Out+".part",job.Out,true);
        }
        if(job.Do=="plans"){
            var plans=NetSchool.Plans(foe).Select(p=>(JsonNode)new JsonObject{["File"]=p.File,["Kind"]=p.Kind,["Shape"]=JsonSerializer.SerializeToNode(p.Shape),
                ["Weights"]=Design.Make(p.Kind,foe.Inputs,foe.Outputs,p.Shape).Weights}).ToArray();
            Save(job.Out,new JsonObject{["Name"]=foe.Name,["Inputs"]=foe.Inputs,["States"]=foe.States,["Outputs"]=foe.Outputs,["Plans"]=new JsonArray(plans)}.ToJsonString());
            return;
        }
        if(job.Do=="gather" && job.Net==null){
            var blank=new Dense(new Mind(foe.Inputs,8,foe.Outputs));
            Fight(()=>blank);
            return;
        }
        var design=Design.Make(job.Kind,foe.Inputs,foe.Outputs,job.Shape);
        var bytes=Convert.FromBase64String((string)JsonNode.Parse(File.ReadAllText(job.Net))["Weights"]);
        var weights=new float[design.Weights];
        if(bytes.Length!=weights.Length*4)throw new InvalidDataException($"{job.Net} has {bytes.Length/4} weights, and the design needs {weights.Length}");
        Buffer.BlockCopy(bytes,0,weights,0,bytes.Length);
        switch(job.Do){
            case "gather":
                Fight(()=>new NetBrain(design,weights));
                break;
            case "grade":
                var g=NetSchool.Measure(pupil,new NetBrain(design,weights),job.People,job.First,NetSchool.Memory.All,false,job.Skill,job.Real);
                Save(job.Out,new JsonObject{["Hits"]=g.Hits,["Error"]=g.Error,["Seconds"]=g.Seconds,["Wins"]=g.Kills}.ToJsonString());
                break;
            case "answers":
                var all=new List<float>();
                var graph=new Graph(weights);
                foreach(var book in NetSchool.Open(job.Pool)){
                    var memory=design.Fresh(graph);
                    foreach(var step in book){
                        graph.Recycle();
                        if(step.Facts!=null){if(design.Remembers){design.Observe(graph,memory,step.Facts);graph.Keep(memory);}}
                        else if(!float.IsNaN(step.Harm))all.Add(design.Values(graph,step.Seen,memory).V[step.Output]);
                    }
                }
                var raw=new byte[all.Count*4];
                Buffer.BlockCopy(all.ToArray(),0,raw,0,raw.Length);
                File.WriteAllBytes(job.Out,raw);
                break;
            default:throw new ArgumentException("No job is called "+job.Do);
        }
    }
    // A file that exists is complete, so a run that was stopped can go on.
    static void Save(string file,string text){File.WriteAllText(file+".part",text);File.Move(file+".part",file,true);}
}
