using CommunityToolkit.Mvvm.Input;
using lab4.Models;

namespace lab4.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}