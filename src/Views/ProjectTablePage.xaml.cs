// Defines the code-behind class for the project table page.
// Imports the existing Project model.
using KartProsjekt.Models;
// Imports WinUI event argument types.
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
// Imports collections that notify the UI about changes.
using System.Collections.ObjectModel;

namespace KartProsjekt.Views;

public sealed partial class ProjectTablePage : Page
{
    public ProjectTablePage()
    {
        InitializeComponent();
        // Subscribes to the page loading event.
        Loaded += ProjectTablePage_Loaded;
    }
    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        DataContext = e.Parameter as ProjectTableViewModel
            ?? throw new InvalidOperationException(
                "ProjectTablePage requires a ProjectTableViewModel.");
    }

    // Loads database projects when the page is displayed.
    private async void ProjectTablePage_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        if (DataContext is ProjectTableViewModel viewModel)
        {
            await viewModel.LoadProjectsAsync();
        }
    }
}
