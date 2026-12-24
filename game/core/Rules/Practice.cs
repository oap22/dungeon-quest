/// <summary>How one practice fight differs from the story. The story has none.</summary>
/// <param name="Brain">The net to fight. Null keeps the one that the game uses.</param>
/// <param name="Guesses">The foe picks at random, as before any training.</param>
/// <param name="Learns">The foe notes habits and takes lessons, as in the story.</param>
internal sealed record PracticeFight(Brain Brain,bool Guesses,bool Learns);

public sealed partial class Visit
{
    internal PracticeFight Practice;
}
