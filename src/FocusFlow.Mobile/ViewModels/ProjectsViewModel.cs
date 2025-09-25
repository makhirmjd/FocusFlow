using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FocusFlow.Core.Application.Services;
using FocusFlow.Core.Domain.Entities;
using System.Collections.ObjectModel;

namespace FocusFlow.Mobile.ViewModels;

public partial class ProjectsViewModel(ProjectQueryService projectQueryService) : ObservableObject
{
    public ObservableCollection<Project> Projects { get; } = [];

    [ObservableProperty]
    private bool isBusy;

    [RelayCommand]
    public async Task LoadProjectsAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            Projects.Clear();

            var projects = await projectQueryService.GetAllWithTasksAndTagsAsync();

            foreach (var project in projects)
                Projects.Add(project);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
