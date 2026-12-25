using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

/// <summary>Fights for a trainer outside C#, such as tools/gpu_school.py. The rules and the nets that fight stay here, so there is no second copy of them.
/// QUEST_JOBS names a JSON file with a list of jobs. Every job names a net by Kind, Shape and Net, a file with its Weights.</summary>
static class FightJobs
{
    /// <param name="Do">"plans" writes the sizes of the boss and of every design. "gather" writes practice fights. "answers" writes the guess for every scored choice of a pool.
    /// "grade" measures the net on new opponents.</param>
    sealed record Job(string Do,string Out,string Kind=null,Dictionary<string,int> Shape=null,string Net=null,int First=0,int People=0,float Curiosity=.35f,string Pool=null,float Skill=0,bool Real=false);

    internal static void Run(string file)
    {
        var pupil=BossSchool.Pick();
        var foe=pupil.Plan;
        foreach(var job in JsonSerializer.Deserialize<Job[]>(File.ReadAllText(file))){
            if(job.Do=="plans"){
                var plans=NetSchool.Plans(foe).Select(p=>(JsonNode)new JsonObject{["File"]=p.File,["Kind"]=p.Kind,["Shape"]=JsonSerializer.SerializeToNode(p.Shape),
                    ["Weights"]=Design.Make(p.Kind,foe.Inputs,foe.Outputs,p.Shape).Weights}).ToArray();
                Save(job.Out,new JsonObject{["Name"]=foe.Name,["Inputs"]=foe.Inputs,["States"]=foe.States,["Outputs"]=foe.Outputs,["Plans"]=new JsonArray(plans)}.ToJsonString());
                continue;
            }
            var design=Design.Make(job.Kind,foe.Inputs,foe.Outputs,job.Shape);
            var bytes=Convert.FromBase64String((string)JsonNode.Parse(File.ReadAllText(job.Net))["Weights"]);
            var weights=new float[design.Weights];
            if(bytes.Length!=weights.Length*4)throw new InvalidDataException($"{job.Net} has {bytes.Length/4} weights, and the design needs {weights.Length}");
            Buffer.BlockCopy(bytes,0,weights,0,bytes.Length);
            switch(job.Do){
                case "gather":
                    NetSchool.Write(NetSchool.Gather(pupil,()=>new NetBrain(design,weights),job.First,job.People,job.Curiosity),job.Out+".part");
                    File.Move(job.Out+".part",job.Out,true);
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
    }
    // A file that exists is complete, so a run that was stopped can go on.
    static void Save(string file,string text){File.WriteAllText(file+".part",text);File.Move(file+".part",file,true);}
}
