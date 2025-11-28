using System;
using System.Threading.Tasks;

namespace PoGroove.Desktop.Services;

public interface IAudioService
{
    event EventHandler<TimeSpan>? PositionChanged;
    event EventHandler? PlaybackStarted;
    event EventHandler? PlaybackPaused;
    event EventHandler? PlaybackStopped;
    event EventHandler? TrackEnded;

    Task LoadTrackAsync(string filePath);
    Task PlayAsync();
    Task PauseAsync();
    Task StopAsync();
    Task SeekAsync(TimeSpan position);
    void SetVolume(float volume);
    
    TimeSpan GetPosition();
    TimeSpan GetDuration();
    bool IsPlaying { get; }
    string CurrentFilePath { get; }
}