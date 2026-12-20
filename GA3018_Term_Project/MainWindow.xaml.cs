using GA3018_Term_Project.Repository;
using GA3018_Term_Project.ViewModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GA3018_Term_Project
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = new SourceViewModel(new SqlSourceRepository(), () => {
                var viewModel = new SourceLogViewModel();
                var dialog = new SourceDlg(viewModel) { Owner = this };
                return dialog.ShowDialog() == true ? viewModel.Result : null;
            });
        }
    }
}