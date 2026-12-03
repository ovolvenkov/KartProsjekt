using CommunityToolkit.Mvvm.ComponentModel;
// Imports the MVVM command generation functionality.
using CommunityToolkit.Mvvm.Input;
using KartProsjekt.Models;
using KartProsjekt.Services;
using KartProsjekt.ViewModels;
// Imports the native WinUI table data source and sorting APIs.
using Microsoft.UI.Xaml.Controls.Tabular;
using System.Collections.ObjectModel;
// Provides LINQ operations for ordering sorting criteria.
using System.Linq;

public partial class ProjectTableViewModel : ObservableObject
{
    // Stores the injected project service.
    private readonly ProjectService _projectService;

    // Receives ProjectService from the DI container.
    public ProjectTableViewModel(ProjectService projectService)
    {
        _projectService = projectService;
        TableSource = TableViewSource.From(Projects);

        // Adds the primary sorting criterion.
        SortDescriptors.Add(new ProjectSortDescriptor(
            nameof(Project.Municipality),
            "Municipality",
            SortDirection.Ascending,
            1));

        // Adds the secondary sorting criterion.
        SortDescriptors.Add(new ProjectSortDescriptor(
            nameof(Project.Budget),
            "Budget",
            SortDirection.Descending,
            2));

        ApplySorting();
    }

    // Stores projects loaded from the database.
    public ObservableCollection<Project> Projects { get; } = new();
    // Exposes a sortable and filterable view of the project collection.
    public TableViewSource TableSource { get; }

    // Stores all active sorting criteria.
    public ObservableCollection<ProjectSortDescriptor>
        SortDescriptors
    { get; } = new();

    // Loads projects from SQL Server into the observable collection.
    public async Task LoadProjectsAsync()
    {
        var projects = await _projectService.GetAllAsync();

        Projects.Clear();

        foreach (var project in projects)
        {
            Projects.Add(project);
        }
    }

    // Applies all active sorting criteria in priority order.
    private void ApplySorting()
    {
        TableSource.ClearSort();

        foreach (var descriptor in SortDescriptors.OrderBy(d => d.Priority))
        {
            TableSource.Sort(
                descriptor.PropertyName,
                descriptor.Direction);
        }
    }
}