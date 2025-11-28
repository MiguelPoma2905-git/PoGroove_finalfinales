using NAudio.Wave;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Timers;

namespace PoGroove.Desktop.Services;

public class AudioService : IAudioService, IDisposable
{
    private IWavePlayer? _wavePlayer;
    private AudioFileReader? _audioFileReader;
    private Timer? _positionTimer;
    private bool _isDisposed;

    public event EventHandler<TimeSpan>? PositionChanged;
    public event EventHandler? PlaybackStarted;
    public event EventHandler? PlaybackPaused;
    public event EventHandler? PlaybackStopped;
    public event EventHandler? TrackEnded;

    public bool IsPlaying { get; private set; }
    public string CurrentFilePath { get; private set; } = string.Empty;

    public AudioService()
    {
        _positionTimer = new Timer(100);
        _positionTimer.Elapsed += OnPositionTimerElapsed;
    }

    public async Task LoadTrackAsync(string filePath)
    {
        await Task.Run(() =>
        {
            Stop();

            try
            {
                _wavePlayer = new WaveOutEvent();

                // Try primary reader
                try
                {
                    _audioFileReader = new AudioFileReader(filePath);
                    _wavePlayer.Init(_audioFileReader);
                }
                catch (Exception primaryEx)
                {
                    Console.WriteLine($"⚠️ [AudioService] AudioFileReader failed: {primaryEx.Message}");
                    // Fallback for FLAC: try MediaFoundationReader (Windows 10+ supports FLAC)
                    var ext = Path.GetExtension(filePath)?.ToLowerInvariant();
                    if (ext == ".flac")
                    {
                        try
                        {
                            var mfReader = new MediaFoundationReader(filePath);
                            _audioFileReader = null;
                            _wavePlayer.Init(mfReader);
                            // keep mfReader alive by assigning to _audioFileReader? instead wrap in an IWaveProvider field
                        }
                        catch (Exception mfEx)
                        {
                            throw new InvalidOperationException($"No se pudo reproducir el archivo FLAC: {mfEx.Message}");
                        }
                    }
                    else
                    {
                        throw;
                    }
                }

                _wavePlayer.PlaybackStopped += OnPlaybackStopped;
                CurrentFilePath = filePath;
                
                // Resetear estado
                IsPlaying = false;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al cargar el archivo: {ex.Message}", ex);
            }
        });
    }

    public Task PlayAsync()
    {
        if (_wavePlayer == null || _audioFileReader == null)
            return Task.CompletedTask;

        _wavePlayer.Play();
        IsPlaying = true;
        _positionTimer?.Start();
        PlaybackStarted?.Invoke(this, EventArgs.Empty);
        
        return Task.CompletedTask;
    }

    public Task PauseAsync()
    {
        if (_wavePlayer == null) 
            return Task.CompletedTask;

        _wavePlayer.Pause();
        IsPlaying = false;
        _positionTimer?.Stop();
        PlaybackPaused?.Invoke(this, EventArgs.Empty);
        
        return Task.CompletedTask;
    }

    public Task StopAsync()
    {
        Stop();
        PlaybackStopped?.Invoke(this, EventArgs.Empty);
        return Task.CompletedTask;
    }

    public Task SeekAsync(TimeSpan position)
    {
        if (_audioFileReader != null)
        {
            _audioFileReader.CurrentTime = position;
            PositionChanged?.Invoke(this, position);
        }
        return Task.CompletedTask;
    }

    public void SetVolume(float volume)
    {
        if (_wavePlayer != null)
        {
            _wavePlayer.Volume = Math.Clamp(volume, 0f, 1f);
        }
    }

    public TimeSpan GetPosition()
    {
        return _audioFileReader?.CurrentTime ?? TimeSpan.Zero;
    }

    public TimeSpan GetDuration()
    {
        return _audioFileReader?.TotalTime ?? TimeSpan.Zero;
    }

    private void OnPositionTimerElapsed(object? sender, ElapsedEventArgs e)
    {
        if (_audioFileReader != null)
        {
            PositionChanged?.Invoke(this, _audioFileReader.CurrentTime);
        }
    }

    private void OnPlaybackStopped(object? sender, StoppedEventArgs e)
    {
        _positionTimer?.Stop();
        IsPlaying = false;
        
        if (_audioFileReader != null && 
            _audioFileReader.CurrentTime >= _audioFileReader.TotalTime - TimeSpan.FromMilliseconds(100))
        {
            TrackEnded?.Invoke(this, EventArgs.Empty);
        }
        
        PlaybackStopped?.Invoke(this, EventArgs.Empty);
    }

    private void Stop()
    {
        _positionTimer?.Stop();
        _wavePlayer?.Stop();
        
        if (!_isDisposed)
        {
            _wavePlayer?.Dispose();
            _audioFileReader?.Dispose();
        }
        
        _wavePlayer = null;
        _audioFileReader = null;
        IsPlaying = false;
        CurrentFilePath = string.Empty;
    }

    public void Dispose()
    {
        if (_isDisposed) return;
        
        _isDisposed = true;
        Stop();
        _positionTimer?.Dispose();
        _positionTimer = null;
        
        GC.SuppressFinalize(this);
    }
}