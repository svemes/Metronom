using Android.Media;
using MetronomApp.Models;
using Microsoft.Maui.Storage;

namespace MetronomApp.Services;

/// <summary>
/// High-performance audio service using Android SoundPool.
/// Optimized for fast, repeated sound playback without distortion.
/// </summary>
public class SoundPoolAudioService : IAudioService
{
    private SoundPool? _soundPool;
    private int _accentSoundId;
    private int _normalSoundId;
    private bool _isInitialized;
    private SoundSetType _currentSoundSet = SoundSetType.Beeps;

    public async Task InitializeAsync(SoundSetType soundSet = SoundSetType.Beeps)
    {
        _currentSoundSet = soundSet;

        var audioAttributes = new AudioAttributes.Builder()
            ?.SetUsage(AudioUsageKind.Media)
            ?.SetContentType(AudioContentType.Music)
            ?.Build();

        if (audioAttributes == null) return;

        _soundPool ??= new SoundPool.Builder()
            ?.SetMaxStreams(2)
            ?.SetAudioAttributes(audioAttributes)
            ?.Build();

        if (_soundPool == null) return;

        await LoadSoundsAsync(soundSet);

        _isInitialized = true;
        await Task.Delay(100); // Ensure sounds are loaded before playing
    }

    public async Task SetSoundSetAsync(SoundSetType soundSet)
    {
        if (_currentSoundSet == soundSet && _isInitialized) return;

        _isInitialized = false;
        await LoadSoundsAsync(soundSet);
        _currentSoundSet = soundSet;
        _isInitialized = true;
    }

    private async Task LoadSoundsAsync(SoundSetType soundSet)
    {
        if (_soundPool == null) return;

        byte[] accentBytes;
        byte[] normalBytes;

        if (soundSet == SoundSetType.Drums)
        {
            accentBytes = AudioGenerator.GenerateKick();
            normalBytes = AudioGenerator.GenerateHiHat();
        }
        else
        {
            accentBytes = AudioGenerator.GenerateBeep(1200, 50, 0.4);
            normalBytes = AudioGenerator.GenerateBeep(800, 50, 0.3);
        }

        var accentPath = Path.Combine(FileSystem.CacheDirectory, "accent.wav");
        var normalPath = Path.Combine(FileSystem.CacheDirectory, "normal.wav");

        await File.WriteAllBytesAsync(accentPath, accentBytes);
        await File.WriteAllBytesAsync(normalPath, normalBytes);

        _accentSoundId = _soundPool.Load(accentPath, 1);
        _normalSoundId = _soundPool.Load(normalPath, 1);
    }

    public Task PlayAccentAsync()
    {
        if (_soundPool != null && _isInitialized)
            _soundPool.Play(_accentSoundId, 1.0f, 1.0f, 1, 0, 1.0f);
        return Task.CompletedTask;
    }

    public Task PlayNormalAsync()
    {
        if (_soundPool != null && _isInitialized)
            _soundPool.Play(_normalSoundId, 1.0f, 1.0f, 1, 0, 1.0f);
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _soundPool?.Release();
        _soundPool?.Dispose();
        _soundPool = null;
        _isInitialized = false;
    }
}

