using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

/// <summary>Runs independent checks on all cores. What they print, and the first one that fails, stay in the order of the list.</summary>
static class Together
{
    /// <summary>Sends each line to the check that printed it. A check that starts threads of its own takes its page along.</summary>
    sealed class Pages(TextWriter all):TextWriter
    {
        internal readonly AsyncLocal<TextWriter> Page=new();
        TextWriter To=>Page.Value ?? all;
        public override Encoding Encoding=>all.Encoding;
        public override void Write(char c)=>To.Write(c);
        public override void Write(string text)=>To.Write(text);
        public override void WriteLine(string text)=>To.WriteLine(text);
        public override void Flush()=>To.Flush();
    }
    /// <summary>Prints each page as soon as all pages before it are out.</summary>
    internal static void Print(IReadOnlyList<Action> checks)
    {
        var old=Console.Out;
        var pages=new Pages(old);
        Console.SetOut(pages);
        try{
            var tasks=checks.Select(check=>Task.Run(()=>{
                var page=new StringWriter();
                pages.Page.Value=TextWriter.Synchronized(page);
                Exception broken=null;
                try{check();}catch(Exception e){broken=e;}
                return (Text:page.ToString(),Broken:broken);
            })).ToArray();
            foreach(var task in tasks){
                var (text,broken)=task.Result;
                old.Write(text);
                if(broken!=null)ExceptionDispatchInfo.Capture(broken).Throw();
            }
        }finally{Console.SetOut(old);}
    }
    /// <summary>For checks that print nothing, inside a check of the list.</summary>
    internal static void Run(IReadOnlyList<Action> checks)
    {
        var broken=new Exception[checks.Count];
        int first=checks.Count;
        // One index at a time, because one fight can take a hundred times longer than another.
        Parallel.ForEach(System.Collections.Concurrent.Partitioner.Create(Enumerable.Range(0,checks.Count),System.Collections.Concurrent.EnumerablePartitionerOptions.NoBuffering),i=>{
            // After a failure only the checks before it still matter.
            if(i>Volatile.Read(ref first))return;
            try{checks[i]();}catch(Exception e){broken[i]=e;int now;while(i<(now=Volatile.Read(ref first)) && Interlocked.CompareExchange(ref first,i,now)!=now){}}
        });
        if(first<checks.Count)ExceptionDispatchInfo.Capture(broken[first]).Throw();
    }
}
