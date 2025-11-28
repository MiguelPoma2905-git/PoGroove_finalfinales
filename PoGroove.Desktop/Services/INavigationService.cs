using System;

namespace PoGroove.Desktop.Services;

public interface INavigationService
{
    event EventHandler<object?>? NavigationChanged;
    void NavigateTo<TViewModel>() where TViewModel : class;
    void NavigateTo(object viewModel);
    void GoBack();
    bool CanGoBack { get; }
}