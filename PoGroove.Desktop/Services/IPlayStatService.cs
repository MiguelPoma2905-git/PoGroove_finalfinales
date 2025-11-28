using PoGroove.Desktop.Models;
using System.Threading.Tasks;

namespace PoGroove.Desktop.Services;

public interface IPlayStatService
{
    Task RecordPlayAsync(int trackId);
    Task<UserStats> GetStatsAsync(string period);
}