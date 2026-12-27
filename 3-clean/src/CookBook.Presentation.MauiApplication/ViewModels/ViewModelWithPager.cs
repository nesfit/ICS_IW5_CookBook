using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookBook.Application.Abstraction;
using CookBook.Application.Shared;
using CookBook.Presentation.MauiApplication.Models;
using CookBook.Presentation.MauiApplication.Services.Interfaces;

namespace CookBook.Presentation.MauiApplication.ViewModels;

public partial class ViewModelWithPager<TFilter, TSortParameter>(IMessengerService messengerService)
    : ViewModelBase(messengerService)
    where TFilter : IFilter<TSortParameter>, new()
{
    // Long enough to wait for the next letter, short enough not to be noticed.
    private static readonly TimeSpan TypingDelay = TimeSpan.FromMilliseconds(300);

    private CancellationTokenSource? _currentLoad;

    [ObservableProperty]
    public partial ObservableCollection<PageItem> PageNumbers { get; set; } = [];

    protected int CurrentPage => PagingOptions.PageIndex + 1;
    
    public virtual TFilter Filter { get; set; } = new();

    public PagingOptions PagingOptions { get; set; } = new ()
    {
        PageIndex = 0,
        PageSize = 5
    };

    protected virtual Task LoadPageAsync(CancellationToken cancellationToken)
        => Task.CompletedTask;

    /// <summary>
    /// Loads the page again. A new load cancels the previous one, so an old answer never replaces a newer one.
    /// </summary>
    protected async Task ReloadPageAsync(TimeSpan delay = default)
    {
        _currentLoad?.Cancel();
        using var load = new CancellationTokenSource();
        _currentLoad = load;

        try
        {
            await Task.Delay(delay, load.Token);
            await LoadPageAsync(load.Token);
        }
        catch (OperationCanceledException) when (load.IsCancellationRequested)
        {
            // A newer load has started, there is nothing to show.
        }
        finally
        {
            if (_currentLoad == load)
                _currentLoad = null;
        }
    }
    
    [ObservableProperty]
    public partial int TotalItemsCount { get; set; }

    [ObservableProperty]
    public partial int TotalPages { get; set; }
    
    [RelayCommand]
    private async Task ApplyFilterAsync()
    {
        PagingOptions.PageIndex = 0;
        await ReloadPageAsync();
    }
    
    /// <summary>Runs after every change of the searched text.</summary>
    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task SearchAsync()
    {
        PagingOptions.PageIndex = 0;
        await ReloadPageAsync(TypingDelay);
    }

    [RelayCommand]
    private async Task ToFirstPageAsync()
    {
        PagingOptions.PageIndex = 0;
        await ReloadPageAsync();
    }
    
    [RelayCommand]
    private async Task ToPreviousPageAsync()
    {
        if (PagingOptions.PageIndex > 0)
        {
            PagingOptions.PageIndex--;
        }

        await ReloadPageAsync();
    }
    
    [RelayCommand]
    private async Task ToNextPageAsync()
    {
        if (PagingOptions.PageIndex < TotalPages - 1)
        {
            PagingOptions.PageIndex++;
        }

        await ReloadPageAsync();
    }
    
    [RelayCommand]
    private async Task ToLastPageAsync()
    {
        if (TotalPages <= 0)
        {
            return;
        }

        PagingOptions.PageIndex = TotalPages - 1;
        await ReloadPageAsync();
    }

    [RelayCommand]
    private async Task GoToPageAsync(int pageNumber)
    {
        if (pageNumber < 1 || pageNumber > TotalPages)
        {
            return;
        }

        PagingOptions.PageIndex = pageNumber - 1;
        await ReloadPageAsync();
    }

    protected void UpdatePageNumbers()
    {
        PageNumbers.Clear();

        if (TotalPages <= 0)
            return;

        foreach (var i in Enumerable.Range(1, TotalPages))
        {
            var model = new PageItem
            {
                Number = i,
                IsCurrent = i == CurrentPage
            };
            PageNumbers.Add(model);
        }
    }
}
