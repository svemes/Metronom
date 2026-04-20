using MetronomApp.Models;
using Microsoft.Maui.Storage;

namespace MetronomApp.Services;

public class MetronomeService : IDisposable
{
    private readonly IAudioService _audioService;
    private readonly object _lock = new();
    private System.Threading.Timer? _timer;
    private int _currentBeat;
    private bool _isRunning;

    private const string KeyBpm = "metronome_bpm";
    private const string KeyBeatsPerBar = "metronome_beats_per_bar";
    private const string KeyBeatNote = "metronome_beat_note";
    private const string KeySoundSet = "metronome_sound_set";
    private const int SaveDebounceMs = 500;

    private System.Threading.Timer? _saveTimer;

    public MetronomeSettings Settings { get; } = new();
    public SoundSetType CurrentSoundSet { get; private set; } = SoundSetType.Beeps;
    public bool IsRunning => _isRunning;
    public event EventHandler<int>? BeatChanged;

    public MetronomeService(IAudioService audioService)
    {
        _audioService = audioService;
        LoadSettings();
    }

    public void SetBpm(int bpm)
    {
        Settings.Bpm = bpm;
        DebounceSave();
    }

    public void SetTimeSignature(TimeSignature ts)
    {
        Settings.BeatsPerBar = ts.BeatsPerBar;
        Settings.BeatNote = ts.BeatNote;
        Preferences.Set(KeyBeatsPerBar, ts.BeatsPerBar);
        Preferences.Set(KeyBeatNote, ts.BeatNote);
    }

    public async Task SetSoundSetAsync(SoundSetType soundSet)
    {
        CurrentSoundSet = soundSet;
        Preferences.Set(KeySoundSet, (int)soundSet);
        await _audioService.SetSoundSetAsync(soundSet);
    }

    private void DebounceSave()
    {
        _saveTimer?.Dispose();
        _saveTimer = new System.Threading.Timer(_ =>
        {
            Preferences.Set(KeyBpm, Settings.Bpm);
            _saveTimer?.Dispose();
            _saveTimer = null;
        }, null, SaveDebounceMs, Timeout.Infinite);
    }

    private void LoadSettings()
    {
        Settings.Bpm = Preferences.Get(KeyBpm, Settings.Bpm);
        Settings.BeatsPerBar = Preferences.Get(KeyBeatsPerBar, Settings.BeatsPerBar);
        Settings.BeatNote = Preferences.Get(KeyBeatNote, Settings.BeatNote);
        CurrentSoundSet = (SoundSetType)Preferences.Get(KeySoundSet, (int)SoundSetType.Beeps);
    }

    public async Task PreloadSoundsAsync()
    {
        await _audioService.InitializeAsync(CurrentSoundSet);
    }

    public async Task StartAsync()
    {
        lock (_lock)
        {
            if (_isRunning) return;
            _isRunning = true;
            _currentBeat = 0;
        }

        // Play first beat immediately (sounds already preloaded)
        await OnBeatAsync();

        lock (_lock)
        {
            if (!_isRunning) return;
            _timer = new System.Threading.Timer(
                async _ => await OnBeatAsync(),
                null,
                TimeSpan.FromMilliseconds(Settings.IntervalMs),
                TimeSpan.FromMilliseconds(Settings.IntervalMs));
        }
    }

    public void Stop()
    {
        lock (_lock)
        {
            _isRunning = false;
            _timer?.Dispose();
            _timer = null;
            _currentBeat = 0;
        }
    }

    public void UpdateTempo()
    {
        lock (_lock)
        {
            if (_isRunning && _timer != null)
            {
                // Update the timer interval - use interval for first parameter too
                var interval = TimeSpan.FromMilliseconds(Settings.IntervalMs);
                _timer.Change(interval, interval);
            }
        }
    }

    private async Task OnBeatAsync()
    {
        if (!_isRunning) return;

        int currentBeat;
        lock (_lock)
        {
            _currentBeat = (_currentBeat % Settings.BeatsPerBar) + 1;
            currentBeat = _currentBeat;
        }

        BeatChanged?.Invoke(this, currentBeat);

        try
        {
            if (currentBeat == 1)
            {
                await _audioService.PlayAccentAsync();
            }
            else
            {
                await _audioService.PlayNormalAsync();
            }
        }
        catch
        {
            // Ignore audio errors to prevent crashes
        }
    }

    public void Dispose()
    {
        // Flush any pending save before disposing
        if (_saveTimer != null)
        {
            Preferences.Set(KeyBpm, Settings.Bpm);
            _saveTimer.Dispose();
            _saveTimer = null;
        }
        Stop();
        _audioService.Dispose();
    }
}
