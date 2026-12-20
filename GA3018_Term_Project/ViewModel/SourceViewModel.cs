using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GA3018_Term_Project.Model;
using GA3018_Term_Project.Repository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace GA3018_Term_Project.ViewModel
{
    public partial class SourceViewModel(
        RepositoryInterface repository,
        Func<Source?> showLog
    ) : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Source> _sources = new(repository.GetAllSource());

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(RemoveSourceCommand))]
        private Source? _selected;

        [ObservableProperty]
        private string _search = "";

        partial void OnSearchChanged(string value)
        {
            Refresh();
        }

        private void Refresh()
        {
            Sources = string.IsNullOrWhiteSpace(Search)
                ? new ObservableCollection<Source>(repository.GetAllSource())
                : new ObservableCollection<Source>(repository.GetSource(Search));
        }

        [RelayCommand]
        private void AddSource()
        {
            if (showLog() is { } val)
            {
                repository.AddSource(val);
                Refresh();
            }
        }

        private bool HasSelection() => Selected is not null;

        [RelayCommand(CanExecute = nameof(HasSelection))]
        private void RemoveSource()
        {
            if (Selected is { } val)
            {
                repository.RemoveSource(val.Id);
                Refresh();
            }
        }



    }
}
