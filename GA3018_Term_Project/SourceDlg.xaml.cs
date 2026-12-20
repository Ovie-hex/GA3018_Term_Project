using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using GA3018_Term_Project.ViewModel;

namespace GA3018_Term_Project
{
    /// <summary>
    /// SourceDlg.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class SourceDlg : Window
    {
        public SourceDlg(SourceLogViewModel viewModel)
        {
            InitializeComponent();

            DataContext = viewModel;
            viewModel.CloseRequested += OnCloseRequested;
            Closed += (_, _) => viewModel.CloseRequested -= OnCloseRequested;
        }

        private void OnCloseRequested(bool accepted) => DialogResult = accepted;
    }
}
