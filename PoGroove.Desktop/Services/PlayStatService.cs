using PoGroove.Desktop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PoGroove.Desktop.Services;

public class PlayStatService : IPlayStatService
{
    private readonly List<PlayRecord> _playRecords = new();

    public Task RecordPlayAsync(int trackId)
    {
        _playRecords.Add(new PlayRecord
        {
            TrackId = trackId,
            PlayedAt = DateTime.Now
        });

        return Task.CompletedTask;
    }

    public Task<UserStats> GetStatsAsync(string period)
    {
        var filteredRecords = FilterByPeriod(_playRecords, period);

        var stats = new UserStats
        {
            TotalPlays = filteredRecords.Count,
            UniqueTracks = filteredRecords.Select(r => r.TrackId).Distinct().Count(),
            TotalListeningSeconds = filteredRecords.Count * 180,
            TopTracks = new List<TrackStat>(),
            TopAlbums = new List<AlbumStat>()
        };

        return Task.FromResult(stats);
    }

    private List<PlayRecord> FilterByPeriod(List<PlayRecord> records, string period)
    {
        var now = DateTime.Now;

        return period switch
        {
            "Last 7 Days" => records.Where(r => r.PlayedAt >= now.AddDays(-7)).ToList(),
            "Last 30 Days" => records.Where(r => r.PlayedAt >= now.AddDays(-30)).ToList(),
            "Last 3 Months" => records.Where(r => r.PlayedAt >= now.AddMonths(-3)).ToList(),
            "Last Year" => records.Where(r => r.PlayedAt >= now.AddYears(-1)).ToList(),
            _ => records
        };
    }
}