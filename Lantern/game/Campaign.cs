using Godot;
using System.IO;

// Each section owns its completion trigger. A partial build ends at the last included scene.
internal static class Campaign
{
    static readonly string[] Order=File.ReadAllLines(ProjectSettings.GlobalizePath("res://chapters/order.txt"));

    internal static string Scene(int number)
    {
        if(number<1 || number>Order.Length)return null;
        string key=Order[number-1];
        if(key!=number.ToString("00"))throw new InvalidDataException("Invalid campaign order");
        return $"res://chapters/{key}/Room.tscn";
    }
}
