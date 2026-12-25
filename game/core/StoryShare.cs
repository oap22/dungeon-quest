using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;

// tools/prove.sh plays the story in several processes. The first one plays Chapter I and the first order of Chapter III.
// The others take one part of the rest after another, until none is left.
public partial class Room
{
    /// <summary>Several processes share this story proof.</summary>
    static readonly bool Shared=System.Environment.GetEnvironmentVariable("QUEST_PROOF_SHARE") is {Length:>0};
    /// <summary>A file that the processes of a shared proof keep for each other until its end, or null outside of one.</summary>
    internal static string SharedFile(string name)=>Shared?Path.Combine(System.Environment.GetEnvironmentVariable("QUEST_CHAPTER_TEST"),"parts",name):null;
    partial void HelpRoad(bool west,string directory);
    partial void HelpOrder(int order,string directory);
    /// <summary>Play one free part. The rooms remember what they have seen, so the next part needs a new room.</summary>
    /// <returns>No part was free.</returns>
    bool HelpStory(string directory)
    {
        foreach(string part in new[]{"west","east","1","2","3","4","5"}){
            if(!Take(Path.Combine(directory,"parts",part)))continue;
            bool road=part is "west" or "east";
            Await(directory,road?"chapter-two.json":"weald-first.json");
            if(road)HelpRoad(part=="west",directory);else HelpOrder(int.Parse(part),directory);
            return false;
        }
        return true;
    }
    /// <summary>Only one process can make the file, and that process has the part.</summary>
    static bool Take(string part)
    {
        try{new FileStream(part,FileMode.CreateNew).Dispose();return true;}
        catch(IOException) when(File.Exists(part)){return false;}
    }
    /// <summary>Wait for a save that another process writes. Until then, compile code that the story will need.</summary>
    static void Await(string directory,string save)
    {
        string path=Path.Combine(directory,save);
        // prove.sh writes "over" after the first process, which writes all of these saves.
        bool Ready()=>File.Exists(path) || File.Exists(Path.Combine(directory,"parts","over"));
        if(!Ready())Prepare(Ready);
        while(!Ready())Thread.Sleep(20);
        if(!File.Exists(path))throw new FileNotFoundException("The first part of the story made no save",path);
    }
    static bool prepared;
    static void Prepare(Func<bool> stop)
    {
        if(prepared)return;
        prepared=true;
        int count=0;
        foreach(var type in typeof(Room).Assembly.GetTypes()){
            if(type.ContainsGenericParameters)continue;
            foreach(var method in type.GetMethods(BindingFlags.DeclaredOnly|BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic)){
                if(method.IsAbstract || method.ContainsGenericParameters)continue;
                // This is only a head start. What cannot be compiled ahead waits for its first call.
                try{RuntimeHelpers.PrepareMethod(method.MethodHandle);}catch{}
                if(++count%32==0 && stop())return;
            }
        }
    }
}
