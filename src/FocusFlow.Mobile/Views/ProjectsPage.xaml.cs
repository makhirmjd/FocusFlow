using FocusFlow.Mobile.ViewModels;
using System.Threading.Tasks;

namespace FocusFlow.Mobile.Views;

public partial class ProjectsPage : ContentPage
{
    private readonly ProjectsViewModel projectsViewModel;

    public ProjectsPage(ProjectsViewModel projectsViewModel)
	{
		InitializeComponent();
        this.projectsViewModel = projectsViewModel;
        BindingContext = projectsViewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await projectsViewModel.LoadProjectsAsync();
    }
}