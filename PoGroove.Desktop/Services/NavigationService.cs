using Microsoft.Extensions.DependencyInjection;
using PoGroove.Desktop.ViewModels;
using PoGroove.Desktop.Views;
using Avalonia.Controls;
using System;
using System.Collections.Generic;

namespace PoGroove.Desktop.Services;

public class NavigationService : INavigationService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly Stack<object> _navigationStack = new();

    public event EventHandler<object?>? NavigationChanged;
    public bool CanGoBack => _navigationStack.Count > 1;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void NavigateTo<TViewModel>() where TViewModel : class
    {
        var viewModel = _serviceProvider.GetRequiredService<TViewModel>();
        NavigateTo(viewModel);
    }

    public void NavigateTo(object viewModel)
    {
        try
        {
            Console.WriteLine($"🗺️  [NavigationService] NavigateTo called with ViewModel: {viewModel?.GetType().Name ?? "null"}");
            _navigationStack.Push(viewModel);
            
            Console.WriteLine($"🗺️  [NavigationService] Invoking NavigationChanged event with ViewModel: {viewModel?.GetType().Name}");
            // Pass the ViewModel directly, not the View. Avalonia's DataTemplates will handle creating the View.
            NavigationChanged?.Invoke(this, viewModel);
            Console.WriteLine($"✅ [NavigationService] NavigationChanged event completed");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"❌ [NavigationService] NavigateTo exception: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            throw;
        }
    }

    public void GoBack()
    {
        if (_navigationStack.Count > 1)
        {
            _navigationStack.Pop(); // Remover vista actual
            var previousViewModel = _navigationStack.Peek();
            
            Console.WriteLine($"🗺️  [NavigationService] Going back to: {previousViewModel?.GetType().Name}");
            NavigationChanged?.Invoke(this, previousViewModel);
        }
    }
}