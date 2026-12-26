using System;
using System.Collections.Generic;

/// <summary>Shared combat tuning for campaign weapons. Upgrade zero preserves the practice baseline.</summary>
public static class WeaponCombat
{
    public readonly record struct Profile(string Id, int Hands, float Damage, float Range,
        float ArcCosine, float SwingSeconds, float SpecialSeconds, string Signature,
        bool Charged=false,float ChargeSeconds=0);

    static readonly Profile[] Profiles =
    {
        new("sword",1,1,39,.60f,.30f,0,""), new("rusty-sword",1,.5f,39,.60f,.30f,0,""),
        new("briar",1,1.25f,43,.60f,.30f,0,""),
        new("axe",2,1.75f,35,.45f,.55f,0,""), new("hammer",2,2,35,.45f,.65f,0,"Armor break"),
        new("trident",2,1.25f,55,.88f,.48f,.75f,"Piercing charge",true,.55f),
        new("crescent",2,1.5f,42,.18f,.68f,.9f,"Charged spin",true,.70f),
        new("winter",2,1.35f,42,.45f,.58f,.85f,"Frost wave",true,.65f),
        new("saber",1,.75f,37,.72f,.24f,.65f,"Lunge"),
        new("rapier",1,.9f,45,.93f,.25f,.55f,"Riposte"),
        new("thornlash",1,.65f,90,.18f,.38f,.8f,"Entangle"),
        new("maul",2,2,38,.55f,.72f,.7f,"Heat burst"),
        new("fang",1,1,39,.55f,.30f,.8f,"Phantom step"),
        new("sting",1,.65f,25,.82f,.20f,.65f,"Poison"),
        new("starfall",2,1.5f,0,1,.4f,.8f,"Prismatic arrow",true,1f),
        new("dawnbringer",1,1.1f,40,.58f,.32f,.75f,"Radiant edge"),
        new("needle",1,.8f,58,.96f,.5f,0,"")
    };
    static readonly Dictionary<string, int> Places = new(Array.ConvertAll(Profiles, p => KeyValuePair.Create(p.Id, Array.IndexOf(Profiles, p))));
    // Every frame asks a few times, so the first place to look comes from the length and two letters of the name.
    static int Guess(string id) => (id.Length * 5 + id[0] * 7 + id[^1]) & 127;
    static readonly int[] Guesses = Guessed();
    static int[] Guessed()
    {
        var all = new int[128];
        for (int i = 0; i < Profiles.Length; i++) all[Guess(Profiles[i].Id)] = i;
        return all;
    }
    public static ref readonly Profile For(string id)
    {
        if (string.IsNullOrEmpty(id)) return ref Profiles[0];
        ref readonly var likely = ref Profiles[Guesses[Guess(id)]];
        if (likely.Id == id) return ref likely;
        return ref Profiles[Places.TryGetValue(id, out int at) ? at : 0];
    }
    /// <summary>One to five bars for damage, speed and reach on the Gear page. A bow reaches across the room.</summary>
    public static (int Damage, int Speed, int Reach) Rating(string id)
    {
        var p = For(id);
        return (Bars(p.Damage, .6f, .95f, 1.2f, 1.9f), 6 - Bars(p.SwingSeconds, .25f, .31f, .45f, .6f), p.Range == 0 ? 5 : Bars(p.Range, 30, 38, 44, 60));
    }
    static int Bars(float value, params float[] steps) => 1 + Array.FindAll(steps, step => value > step).Length;
    public static bool IsKnown(string id) => Array.Exists(Profiles, p => p.Id == id);
    public static IReadOnlyList<Profile> All => Profiles;
    public static float Damage(string id, int upgrade) => For(id).Damage * (1 + Math.Clamp(upgrade,0,3) * .15f);
}
