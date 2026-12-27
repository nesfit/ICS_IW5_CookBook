using System.Collections.Specialized;
using CookBook.Presentation.MauiApplication.ViewModels;

namespace CookBook.Presentation.MauiApp.IntegrationTests.ViewModels;

/// <summary>
/// Lists search while the user types. Every letter starts a new search and cancels the previous one.
/// </summary>
public class SearchTests : MauiTestsBase
{
    [Fact]
    public async Task Changing_SearchText_Should_LoadOnlyMatchingIngredients()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var vm = sp.GetRequiredService<IngredientListViewModel>();
            await vm.OnAppearingAsync();

            // Act
            vm.SearchText = "Lem";
            await vm.SearchCommand.ExecutionTask!;

            // Assert
            var item = Assert.Single(vm.Ingredients);
            Assert.Equal(Ingredients.Lemon.Name, item.Name);
        });
    }

    [Fact]
    public async Task Changing_SearchText_Again_Should_CancelThePreviousSearch()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var vm = sp.GetRequiredService<IngredientListViewModel>();
            await vm.OnAppearingAsync();
            var loads = 0;
            vm.Ingredients.CollectionChanged += (_, e) => loads += e.Action == NotifyCollectionChangedAction.Reset ? 1 : 0;

            // Act
            vm.SearchText = "nothing has this name";
            var first = vm.SearchCommand.ExecutionTask!;
            vm.SearchText = "Lem";
            await Task.WhenAll(first, vm.SearchCommand.ExecutionTask!);

            // Assert
            Assert.Single(vm.Ingredients);
            Assert.Equal(1, loads);
        });
    }

    [Fact]
    public async Task Clearing_SearchText_Should_LoadAllRecipes()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var vm = sp.GetRequiredService<RecipeListViewModel>();
            await vm.OnAppearingAsync();
            var all = vm.TotalItemsCount;

            vm.SearchText = "nothing has this name";
            await vm.SearchCommand.ExecutionTask!;
            Assert.Empty(vm.Recipes);

            // Act
            vm.SearchText = "";
            await vm.SearchCommand.ExecutionTask!;

            // Assert
            Assert.Equal(all, vm.TotalItemsCount);
        });
    }
}
