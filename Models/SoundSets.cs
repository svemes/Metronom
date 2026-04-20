namespace MetronomApp.Models;

public enum SoundSetType
{
    Beeps,
    Drums
}

public record SoundSetDefinition(SoundSetType Type, string Label, string AccentLabel, string NormalLabel);

public static class SoundSets
{
    public static readonly IReadOnlyList<SoundSetDefinition> Available =
    [
        new(SoundSetType.Beeps, "Beeps",  "High Beep", "Low Beep"),
        new(SoundSetType.Drums, "Drums",  "Kick",      "Hi-Hat"),
    ];

    public static SoundSetDefinition Default => Available[0];

    public static SoundSetDefinition FromType(SoundSetType type) =>
        Available.FirstOrDefault(s => s.Type == type) ?? Default;
}
