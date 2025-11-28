using System.Threading.Tasks;

namespace PoGroove.Desktop.Services;

public interface IFolderPickerService
{
    Task<string?> PickFolderAsync();
}