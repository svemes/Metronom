namespace MetronomApp.Models;

public record TimeSignature(int BeatsPerBar, int BeatNote, string Label);

public class MetronomeSettings
{
    public int Bpm { get; set; } = 120;
    public int BeatsPerBar { get; set; } = 4;
    public int BeatNote { get; set; } = 4;

    public const int MinBpm = 40;
    public const int MaxBpm = 180;

    public double IntervalMs => 60000.0 / Bpm;

    public static readonly IReadOnlyList<TimeSignature> AvailableTimeSignatures =
    [
        new(2, 4, "2/4"),
        new(3, 4, "3/4"),
        new(4, 4, "4/4"),
        new(5, 4, "5/4"),
        new(6, 8, "6/8"),
        new(7, 8, "7/8"),
        new(12, 8, "12/8"),
    ];
}
