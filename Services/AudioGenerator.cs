namespace MetronomApp.Services;

/// <summary>
/// Generates WAV audio data for metronome sounds
/// </summary>
public static class AudioGenerator
{
    private const int SampleRate = 44100;

    public static byte[] GenerateBeep(int frequency, int durationMs, double volume = 0.3)
    {
        int samples = MsToSamples(durationMs);
        var data = new short[samples];

        for (int i = 0; i < samples; i++)
        {
            double t = i / (double)SampleRate;
            double value = Math.Sin(2 * Math.PI * frequency * t);
            data[i] = (short)(value * ApplyEnvelope(i, samples) * volume * short.MaxValue);
        }

        return BuildWav(data);
    }

    /// <summary>
    /// Kick drum: low sine sweep (100->40 Hz) + click transient
    /// </summary>
    public static byte[] GenerateKick(int durationMs = 180, double volume = 0.9)
    {
        int samples = MsToSamples(durationMs);
        var data = new short[samples];
        var rng = new Random(42);

        for (int i = 0; i < samples; i++)
        {
            double t = i / (double)SampleRate;
            double progress = (double)i / samples;

            // Pitch sweep from 100 Hz down to 40 Hz
            double freq = 100.0 * Math.Pow(40.0 / 100.0, progress);
            double body = Math.Sin(2 * Math.PI * freq * t);

            // Short click transient at the very start
            double click = (i < SampleRate * 0.005) ? (rng.NextDouble() * 2 - 1) * 0.4 : 0;

            // Fast exponential decay
            double envelope = Math.Exp(-progress * 8.0);

            data[i] = (short)((body * envelope + click) * volume * short.MaxValue);
        }

        return BuildWav(data);
    }

    /// <summary>
    /// Hi-Hat: filtered white noise with very fast decay
    /// </summary>
    public static byte[] GenerateHiHat(int durationMs = 60, double volume = 0.6)
    {
        int samples = MsToSamples(durationMs);
        var data = new short[samples];
        var rng = new Random(7);

        double prev = 0;
        for (int i = 0; i < samples; i++)
        {
            double progress = (double)i / samples;

            // White noise
            double noise = rng.NextDouble() * 2 - 1;

            // Simple high-pass: emphasize high frequencies
            double filtered = noise - prev * 0.5;
            prev = noise;

            // Very fast exponential decay
            double envelope = Math.Exp(-progress * 18.0);

            data[i] = (short)(filtered * envelope * volume * short.MaxValue);
        }

        return BuildWav(data);
    }

    private static int MsToSamples(int ms) => (int)(SampleRate * (ms / 1000.0));

    private static double ApplyEnvelope(int i, int samples)
    {
        if (i < SampleRate * 0.005)
            return i / (SampleRate * 0.005);
        if (i > samples - SampleRate * 0.005)
            return (samples - i) / (SampleRate * 0.005);
        return 1.0;
    }

    private static byte[] BuildWav(short[] data)
    {
        using var ms = new MemoryStream();
        using var writer = new BinaryWriter(ms);

        writer.Write(new[] { 'R', 'I', 'F', 'F' });
        writer.Write(36 + data.Length * 2);
        writer.Write(new[] { 'W', 'A', 'V', 'E' });
        writer.Write(new[] { 'f', 'm', 't', ' ' });
        writer.Write(16);
        writer.Write((short)1);     // PCM
        writer.Write((short)1);     // Mono
        writer.Write(SampleRate);
        writer.Write(SampleRate * 2);
        writer.Write((short)2);
        writer.Write((short)16);
        writer.Write(new[] { 'd', 'a', 't', 'a' });
        writer.Write(data.Length * 2);
        foreach (var s in data) writer.Write(s);

        return ms.ToArray();
    }
}
