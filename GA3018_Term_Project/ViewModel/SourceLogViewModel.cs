using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GA3018_Term_Project.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace GA3018_Term_Project.ViewModel
{
    public partial class SourceLogViewModel : ObservableObject
    {
        public SourceType[] SourceTypes { get; } = [SourceType.FrontEnd, SourceType.BackEnd, SourceType.DataManage, SourceType.GameManage];

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(OkCommand))]
        private string _name = "";

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(OkCommand))]
        private SourceType _type = SourceType.None;

        [ObservableProperty]
        private string _description = "설명";

        [ObservableProperty]
        private string _imageUrl = "";

        public Source? Result {  get; private set; }
        public event Action<bool>? CloseRequested;

        private bool CanOk() =>
        !string.IsNullOrWhiteSpace(Name) && !Enum.IsDefined(Type);

        // CanOk가 true일 때만 확인 버튼 활성화
        [RelayCommand(CanExecute = nameof(CanOk))]
        private void Ok()
        {
            Result = new(0, Name.Trim(), Type, Description,
                string.IsNullOrWhiteSpace(ImageUrl) ? null : ImageUrl.Trim());
            CloseRequested?.Invoke(true);
        }

        [RelayCommand]
        private void Cancel() => CloseRequested?.Invoke(false);
    }
}
