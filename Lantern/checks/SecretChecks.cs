using System;

static class SecretChecks
{
    internal static void Run()
    {
        var visit=new Visit();
        visit.CheckSecretActionRoute();
        Console.WriteLine("PASS secret registration, map/reward routes, and boss attack actions");
    }
}
