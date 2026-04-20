using MetronomApp.Models;

namespace MetronomApp.Services;

public interface IAudioService
{
    /// <summary>
    /// Play accent sound (first beat of bar)
    /// </summary>
    Task PlayAccentAsync();

    /// <summary>
    /// Play normal beat sound
    /// </summary>
    Task PlayNormalAsync();

    /// <summary>
    /// Initialize audio resources for the given sound set
    /// </summary>
    Task InitializeAsync(SoundSetType soundSet = SoundSetType.Beeps);

    /// <summary>
    /// Switch to a different sound set (re-initializes audio resources)
    /// </summary>
    Task SetSoundSetAsync(SoundSetType soundSet);

    /// <summary>
    /// Clean up audio resources
    /// </summary>
    void Dispose();
}
