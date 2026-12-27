using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CookBook.Application.Ingredients;
using CookBook.Application.Ingredients.Models;
using CookBook.Presentation.MauiApplication.Messages;
using CookBook.Presentation.MauiApplication.Services;
using CookBook.Presentation.MauiApplication.Services.Interfaces;

namespace CookBook.Presentation.MauiApplication.ViewModels;

public partial class IngredientListViewModel(
    ServiceRunner<IngredientService> ingredientService,
    INavigationService navigationService,
    IMessengerService messengerService)
    : ViewModelWithPager<IngredientFilter, IngredientsSortParameter>(messengerService), IRecipient<IngredientEditMessage>, IRecipient<IngredientDeleteMessage>
{
    [ObservableProperty]
    public partial ObservableCollection<IngredientListResponse> Ingredients { get; set; } = [];
    
    public override IngredientFilter Filter { get; set; } = new();

    public string? SearchText
    {
        get => Filter.Name;
        set
        {
            if (value == Filter.Name)
                return;

            Filter.Name = value;
            OnPropertyChanged();
            SearchCommand.Execute(null);
        }
    }

    protected override async Task LoadDataAsync()
    {
        await base.LoadDataAsync();

        await ReloadPageAsync();
    }
    
    protected override async Task LoadPageAsync(CancellationToken cancellationToken)
    {
        var result = await ingredientService.RunAsync(service => service.GetListAsync(Filter, PagingOptions, cancellationToken));
        cancellationToken.ThrowIfCancellationRequested();

        if (!result.IsSuccess)
        {
            return;
        }

        Ingredients.Clear();
        foreach (var item in result.Value.Items)
        {
            Ingredients.Add(item);
        }
        
        TotalItemsCount = result.Value.TotalItemsCount;
        TotalPages = (int)Math.Ceiling((double)result.Value.TotalItemsCount / PagingOptions.PageSize);
        UpdatePageNumbers();
    }
    
    [RelayCommand]
    private async Task GoToCreateAsync()
    {
        await navigationService.GoToAsync(NavigationService.IngredientCreateRouteRelative);
    }

    [RelayCommand]
    private async Task GoToDetailAsync(Guid id)
    {
        await navigationService.GoToAsync(NavigationService.IngredientDetailRouteRelative,
            new Dictionary<string, object?>
            {
                [nameof(IngredientDetailViewModel.Id)] = id
            }
        );
    }

    public void Receive(IngredientEditMessage message)
    {
        ForceDataRefreshOnNextAppearing();
    }

    public void Receive(IngredientDeleteMessage message)
    {
        ForceDataRefreshOnNextAppearing();
    }
}
