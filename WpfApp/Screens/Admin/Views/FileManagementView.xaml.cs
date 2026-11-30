using System.Windows;
using System.Windows.Controls;
using WpfApp.Screens.Admin.ViewModels;

namespace WpfApp.Screens.Admin.Views
{
    /// <summary>
    /// FileManagementView.xaml の相互作用ロジック
    /// </summary>
    public partial class FileManagementView : UserControl
    {
        public FileManagementView()
        {
            InitializeComponent();

            Loaded += View_Loaded;
        }

        private void View_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is FileManagementViewModel vm)
            {
                vm.GetFiles();
            }
        }
    }
}
