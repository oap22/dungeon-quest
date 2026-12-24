internal sealed partial class EverrootMind
{
    // Written by tools/train_everroot.sh. Do not edit by hand.
    const string Born=
        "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";
}
