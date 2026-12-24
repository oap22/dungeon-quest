using System;
using System.IO;
using System.Linq;

/// <summary>Each sound player needs a Bus. Without one, the four sound levels on the System page do not reach it.</summary>
static class SoundChecks
{
    internal static void Run()
    {
        var loose=Directory.EnumerateFiles("game","*.cs",SearchOption.AllDirectories)
            .Where(file=>File.ReadLines(file).Any(line=>line.Split("new AudioStreamPlayer").Skip(1).Any(made=>!made.Split(';')[0].Contains("Bus=")))).ToArray();
        if(loose.Length>0)throw new Exception("Sound check: a player without a Bus in "+string.Join(", ",loose));
        Console.WriteLine("PASS each sound follows a volume setting");
    }
}
